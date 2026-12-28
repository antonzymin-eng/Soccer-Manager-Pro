"""Checks date arithmetic and a trial 30-round season shape for the youth and growth design, section 3.

Paused work: nothing here is approved or used by the game. See README.md.

Created December 26, 2026. Independent mirror, not the game's code. Run: python3 calendar_check.py
Python's datetime is used only to check the whole-number arithmetic.
"""
import datetime as dt

EPOCH = 20635            # days from 1970-01-01 to 2026-07-01, the date of world day 0
AUTUMN = [w for w in range(20) if w not in (8, 9, 15, 18)]   # 16 rounds, weeks after the opening Saturday
SPRING = [w for w in range(30, 45) if w != 34]               # 14 rounds
WEEKS = AUTUMN + SPRING


def to_date(world_day):
    z = world_day + EPOCH + 719468
    era = z // 146097
    doe = z - era * 146097
    yoe = (doe - doe // 1460 + doe // 36524 - doe // 146096) // 365
    doy = doe - (365 * yoe + yoe // 4 - yoe // 100)
    mp = (5 * doy + 2) // 153
    d = doy - (153 * mp + 2) // 5 + 1
    m = mp + 3 if mp < 10 else mp - 9
    return yoe + era * 400 + (1 if m <= 2 else 0), m, d


def to_day(y, m, d):
    y -= m <= 2
    era = y // 400
    yoe = y - era * 400
    doy = (153 * (m - 3 if m > 2 else m + 9) + 2) // 5 + d - 1
    return era * 146097 + yoe * 365 + yoe // 4 - yoe // 100 + doy - 719468 - EPOCH


def weekday(world_day):          # 0 = Monday; world day 0 is a Wednesday
    return (world_day + 2) % 7


def opening(year):               # first Saturday on or after August 1
    a = to_day(year, 8, 1)
    return a + (5 - weekday(a)) % 7


def season(year):
    return [opening(year) + 7 * w for w in WEEKS]


base = dt.date(2026, 7, 1)
for k in range(0, 200 * 366):
    x = base + dt.timedelta(k)
    assert to_date(k) == (x.year, x.month, x.day) and to_day(x.year, x.month, x.day) == k and weekday(k) == x.weekday()
print("dates: 200 years agree with the calendar in both directions, weekdays included")

s = season(2026)
assert len(s) == 30 and s == sorted(set(s))
for r, known in ((1, (2026, 8, 1)), (16, (2026, 12, 12)), (17, (2027, 2, 27)), (27, (2027, 5, 15)), (30, (2027, 6, 4))):
    diff = s[r - 1] - to_day(*known)
    print(f"2026/27 round {r}: {to_date(s[r-1])}, reported {known}, difference {diff} day(s)")
    assert diff == (1 if r == 30 else 0)     # round 30 is reported as a Friday; this shape uses Saturdays only

print("all 2026/27 rounds:", ", ".join("%d-%02d-%02d" % to_date(d) for d in s))
gap, span, ends, starts = set(), set(), set(), set()
for y in range(2026, 2226):
    a, b = season(y), season(y + 1)
    gap.add(b[0] - a[-1]); span.add(b[0] - a[0]); ends.add(to_date(a[-1])[1:]); starts.add(to_date(a[0])[1:])
print("over 200 seasons: summer days", sorted(gap), "| start to start", sorted(span), "| starts", min(starts), "to", max(starts), "| ends", min(ends), "to", max(ends))
print("days from round 16 to round 17:", s[16] - s[15])
n = sum(season(y)[-1] >= to_day(y + 1, 6, 30) for y in range(2026, 2226))
print("seasons still running on June 30:", n)
