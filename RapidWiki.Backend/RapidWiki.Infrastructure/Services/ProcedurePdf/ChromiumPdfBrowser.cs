using System.ComponentModel;
using Microsoft.Extensions.Logging;
using Microsoft.Playwright;
using RapidWiki.Application.Exceptions;

namespace RapidWiki.Infrastructure.Services.ProcedurePdf;

internal sealed class ChromiumPdfBrowser(ILogger<ChromiumPdfBrowser> logger) : IAsyncDisposable
{
    private static readonly TimeSpan ExportTimeout = TimeSpan.FromSeconds(30);
    private static readonly TimeSpan CloseTimeout = TimeSpan.FromSeconds(5);
    private readonly SemaphoreSlim _exports = new(2, 2);
    private readonly SemaphoreSlim _start = new(1, 1);
    private IPlaywright? _playwright;
    private IBrowser? _browser;

    public async Task<byte[]> RenderAsync(
        Func<IPage, CancellationToken, Task<byte[]>> render, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!_exports.Wait(0))
            throw new ProcedurePdfUnavailableException();

        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        deadline.CancelAfter(ExportTimeout);
        var token = deadline.Token;
        IBrowser? browser = null;
        try
        {
            browser = await GetBrowserAsync(token);
            var creatingContext = browser.NewContextAsync(new BrowserNewContextOptions
            {
                JavaScriptEnabled = false,
                ServiceWorkers = ServiceWorkerPolicy.Block,
                AcceptDownloads = false,
                Offline = true,
            });

            IBrowserContext? context = null;
            try
            {
                context = await creatingContext.WaitAsync(token);
                var page = await context.NewPageAsync().WaitAsync(token);
                return await render(page, token);
            }
            finally
            {
                if (context is not null)
                    await CloseContextAsync(browser, context);
                else
                    _ = CloseCreatedContextAsync(browser, creatingContext);
            }
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning("A renderização de PDF atingiu o limite de tempo.");
            throw new ProcedurePdfUnavailableException();
        }
        catch (Exception exception) when (IsRendererFailure(exception))
        {
            cancellationToken.ThrowIfCancellationRequested();
            logger.LogWarning("O Chromium não conseguiu renderizar o PDF ({ErrorType}).", exception.GetType().Name);
            throw new ProcedurePdfUnavailableException();
        }
        finally
        {
            _exports.Release();
        }
    }

    private async Task<IBrowser> GetBrowserAsync(CancellationToken cancellationToken)
    {
        await _start.WaitAsync(cancellationToken);
        try
        {
            if (_browser is { IsConnected: true } active)
                return active;

            _playwright?.Dispose();
            _playwright = null;
            _browser = null;

            var connecting = Playwright.CreateAsync();
            try
            {
                _playwright = await connecting.WaitAsync(cancellationToken);
            }
            catch (OperationCanceledException)
            {
                _ = DisposeLateConnectionAsync(connecting);
                throw;
            }

            try
            {
                _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
                {
                    Headless = true,
                    ChromiumSandbox = true,
                    Timeout = 10_000,
                });
                return _browser;
            }
            catch
            {
                _playwright.Dispose();
                _playwright = null;
                throw;
            }
        }
        finally
        {
            _start.Release();
        }
    }

    private async Task CloseCreatedContextAsync(IBrowser browser, Task<IBrowserContext> creatingContext)
    {
        try
        {
            var context = await creatingContext.WaitAsync(CloseTimeout);
            await CloseContextAsync(browser, context);
        }
        catch (Exception exception) when (IsRendererFailure(exception))
        {
            await ResetBrowserAsync(browser);
        }
    }

    private async Task CloseContextAsync(IBrowser browser, IBrowserContext context)
    {
        try
        {
            await context.CloseAsync().WaitAsync(CloseTimeout);
        }
        catch (Exception exception) when (IsRendererFailure(exception))
        {
            await ResetBrowserAsync(browser);
        }
    }

    private async Task ResetBrowserAsync(IBrowser browser)
    {
        await _start.WaitAsync();
        try
        {
            if (!ReferenceEquals(_browser, browser))
                return;

            _playwright?.Dispose();
            _playwright = null;
            _browser = null;
        }
        finally
        {
            _start.Release();
        }
    }

    private static async Task DisposeLateConnectionAsync(Task<IPlaywright> connecting)
    {
        try
        {
            using var playwright = await connecting;
        }
        catch (Exception exception) when (IsRendererFailure(exception))
        {
            // The original request has already ended.
        }
    }

    private static bool IsRendererFailure(Exception exception) =>
        exception is PlaywrightException or TimeoutException or IOException
            or Win32Exception or UnauthorizedAccessException;

    public async ValueTask DisposeAsync()
    {
        await _start.WaitAsync();
        try
        {
            if (_browser is { IsConnected: true } browser)
                await browser.CloseAsync().WaitAsync(CloseTimeout);
        }
        catch (Exception exception) when (IsRendererFailure(exception))
        {
            logger.LogWarning("O Chromium foi encerrado após uma falha ({ErrorType}).", exception.GetType().Name);
        }
        finally
        {
            _playwright?.Dispose();
            _playwright = null;
            _browser = null;
            _start.Release();
        }
    }
}
