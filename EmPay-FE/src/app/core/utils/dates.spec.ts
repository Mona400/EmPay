import { currentMonthIso, todayIso } from './dates';

describe('dates', () => {
  it('uses the local date and adds leading zeros', () => {
    const newYear = new Date(2026, 0, 5, 0, 30);

    expect(todayIso(newYear)).toBe('2026-01-05');
    expect(currentMonthIso(newYear)).toBe('2026-01');
  });
});
