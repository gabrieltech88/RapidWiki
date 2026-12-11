export function localDay(year: number, month: number, day: number): Date {
    const date = new Date(0);
    date.setHours(12, 0, 0, 0);
    date.setFullYear(year, month, day);
    return date;
}

export const pad = (number: number) => String(number).padStart(2, "0");

export function dayValue(date: Date): string {
    return String(date.getFullYear()).padStart(4, "0") + "-" + pad(date.getMonth() + 1) + "-" + pad(date.getDate());
}

export function formatLocal(value: string): string {
    if (!value) return "";
    const [date, time] = value.split("T");
    const [year, month, day] = date.split("-");
    return day + "/" + month + "/" + year + (time ? " " + time : "");
}

export function parseLocal(text: string): string | null {
    if (!text.trim()) return "";
    const parts = text.trim().match(/^(\d{2})\/(\d{2})\/(\d{4}) (\d{2}):(\d{2})$/);
    if (!parts) return null;

    const [, day, month, year, hour, minute] = parts;
    if (+year < 1 || +hour > 23 || +minute > 59) return null;

    const date = localDay(+year, +month - 1, +day);
    date.setHours(+hour, +minute);
    const value = year + "-" + month + "-" + day + "T" + hour + ":" + minute;
    return dayValue(date) === value.slice(0, 10) && date.getHours() === +hour && date.getMinutes() === +minute
        ? value
        : null;
}

export function parseDate(text: string): string | null {
    if (!text.trim()) return "";
    const parts = text.trim().match(/^(\d{2})\/(\d{2})\/(\d{4})$/);
    if (!parts) return null;

    const [, day, month, year] = parts;
    const value = year + "-" + month + "-" + day;
    return +year >= 1 && dayValue(localDay(+year, +month - 1, +day)) === value ? value : null;
}
