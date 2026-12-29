/** Today in the user's time zone, as yyyy-MM-dd. */
export function todayIso(now = new Date()): string {
  const month = String(now.getMonth() + 1).padStart(2, '0');
  const day = String(now.getDate()).padStart(2, '0');
  return `${now.getFullYear()}-${month}-${day}`;
}

/** This month in the user's time zone, as yyyy-MM. */
export function currentMonthIso(now = new Date()): string {
  return todayIso(now).slice(0, 7);
}
