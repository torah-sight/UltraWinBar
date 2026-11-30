"""Pictures of UltraWinBar from a copy of it on a desktop nobody sees.

Starts UltraWinBar.exe --automation shots on a new Win32 desktop (CreateDesktop), with its own data folder and the settings
this script writes (4 panels, three time zones, the Hebrew date), talks to it over its pipe, and collects the PNGs it draws.
Nothing on the user's desktop is touched: the copy has its own mutex, settings and logs, and never writes the work area.

usage: python hidden_shots.py --lang en|he|ru --theme light|dark [--exe PATH] [--out FOLDER] [--keep]
"""
import argparse
import ctypes
import json
import os
import pathlib
import shutil
import sys
import time
from ctypes import wintypes as wt

NAME = "shots"
DESKTOP = "UltraWinBarShots"
PIPE = r"\\.\pipe\UltraWinBar.automation." + NAME
GENERIC_ALL = 0x10000000
STILL_ACTIVE = 259

user32 = ctypes.WinDLL("user32", use_last_error=True)
kernel32 = ctypes.WinDLL("kernel32", use_last_error=True)


class STARTUPINFOW(ctypes.Structure):
    _fields_ = [
        ("cb", wt.DWORD), ("lpReserved", wt.LPWSTR), ("lpDesktop", wt.LPWSTR), ("lpTitle", wt.LPWSTR),
        ("dwX", wt.DWORD), ("dwY", wt.DWORD), ("dwXSize", wt.DWORD), ("dwYSize", wt.DWORD),
        ("dwXCountChars", wt.DWORD), ("dwYCountChars", wt.DWORD), ("dwFillAttribute", wt.DWORD),
        ("dwFlags", wt.DWORD), ("wShowWindow", wt.WORD), ("cbReserved2", wt.WORD),
        ("lpReserved2", ctypes.c_void_p), ("hStdInput", wt.HANDLE), ("hStdOutput", wt.HANDLE), ("hStdError", wt.HANDLE),
    ]


class PROCESS_INFORMATION(ctypes.Structure):
    _fields_ = [("hProcess", wt.HANDLE), ("hThread", wt.HANDLE), ("dwProcessId", wt.DWORD), ("dwThreadId", wt.DWORD)]


user32.CreateDesktopW.restype = wt.HANDLE
user32.CreateDesktopW.argtypes = [wt.LPCWSTR, wt.LPCWSTR, ctypes.c_void_p, wt.DWORD, wt.DWORD, ctypes.c_void_p]
user32.CloseDesktop.argtypes = [wt.HANDLE]
kernel32.CreateProcessW.argtypes = [
    wt.LPCWSTR, wt.LPWSTR, ctypes.c_void_p, ctypes.c_void_p, wt.BOOL, wt.DWORD, ctypes.c_void_p, wt.LPCWSTR,
    ctypes.POINTER(STARTUPINFOW), ctypes.POINTER(PROCESS_INFORMATION),
]
kernel32.WaitForSingleObject.argtypes = [wt.HANDLE, wt.DWORD]
kernel32.GetExitCodeProcess.argtypes = [wt.HANDLE, ctypes.POINTER(wt.DWORD)]
kernel32.TerminateProcess.argtypes = [wt.HANDLE, wt.UINT]
kernel32.CloseHandle.argtypes = [wt.HANDLE]

JERUSALEM = {"Name": "Jerusalem", "Region": "Jerusalem District", "Country": "Israel", "CountryCode": "IL",
             "Latitude": 31.7683, "Longitude": 35.2137, "IsCustom": False, "TimeZoneId": "Asia/Jerusalem"}
NEW_YORK = {"Name": "New York City", "Region": "New York", "Country": "United States", "CountryCode": "US",
            "Latitude": 40.7128, "Longitude": -74.006, "IsCustom": False, "TimeZoneId": "America/New_York"}
MOSCOW = {"Name": "Moscow", "Region": "Moscow", "Country": "Russia", "CountryCode": "RU",
          "Latitude": 55.7558, "Longitude": 37.6173, "IsCustom": False, "TimeZoneId": "Europe/Moscow"}

# Four panels (one on every side), the Hebrew date, three clocks; nothing that reaches out (no update check).
SETTINGS = {
    "Language": "System", "Theme": "Modern Glass Light", "AccentColor": "rose", "LightThemeIntroduced": True,
    "Edge": 2, "AdditionalEdges": [0, 1, 3], "TrayEdge": 3, "ClockEdge": 2, "StartButtonEdge": 2,
    "ShowClock": True, "ShowHebrewDate": True, "CheckForUpdates": False,
    "HebrewPlace": JERUSALEM, "SecondPlace": NEW_YORK, "ThirdPlace": MOSCOW,
    "MainTimeZone": "Asia/Jerusalem", "SecondTimeZone": "America/New_York", "ThirdTimeZone": "Europe/Moscow",
    "ShowMainZoneName": True, "ShowSecondZoneName": True, "ShowThirdZoneName": True,
}


THEMES = {"light": "Modern Glass Light", "dark": "Modern Glass"}


def settings_for(lang, theme):
    return {**SETTINGS, "Language": LANGUAGES[lang], "Theme": THEMES[theme], "TaskbarAssignments": assignments()}


LANGUAGES = {"en": "English", "he": "עברית", "ru": "русский"}
# The program names a window's application by its path as the disk spells it (C:\Windows, not C:\WINDOWS), so the paths are resolved.
SYSTEM = pathlib.Path(os.path.realpath(os.path.join(os.environ.get("SystemRoot", r"C:\Windows"), "System32")))
PROGRAM_FILES = pathlib.Path(os.path.realpath(os.environ.get("ProgramFiles", r"C:\Program Files")))
# Classic programs that run on a desktop of their own and give the panels buttons: (program, arguments, the panel it is put on:
# 0 left, 1 top, 2 right, 3 bottom).
APPS = [
    (SYSTEM / "notepad.exe", "{notes}", 0),
    (SYSTEM / "mspaint.exe", "", 1),
    (PROGRAM_FILES / "Windows NT" / "Accessories" / "wordpad.exe", "", 2),
    (SYSTEM / "charmap.exe", "", 3),
]
ZERO = "00000000-0000-0000-0000-000000000000"


def assignments():
    """Which panel each program's buttons go to, so that every side of the screen has some."""
    return [{"DesktopId": ZERO, "Identifier": "exe:" + str(exe), "Edge": edge, "Mode": 0} for exe, _, edge in APPS]


def default_exe():
    return pathlib.Path(os.environ["LOCALAPPDATA"]) / "Programs" / "UltraWinBar" / "UltraWinBar.exe"


def spawn(exe, arguments, desktop, cwd):
    """Starts a program on the desktop; returns its process information."""
    startup = STARTUPINFOW()
    startup.cb = ctypes.sizeof(startup)
    startup.lpDesktop = desktop
    info = PROCESS_INFORMATION()
    command = ctypes.create_unicode_buffer(f'"{exe}" {arguments}'.strip())
    if not kernel32.CreateProcessW(str(exe), command, None, None, False, 0, None, str(cwd), ctypes.byref(startup), ctypes.byref(info)):
        raise OSError(ctypes.get_last_error(), f"CreateProcess failed for {exe}")
    return info


def finish(info, seconds=20):
    """Waits for a process of ours to end by itself; ends it by its own handle (its pid) when it does not."""
    if kernel32.WaitForSingleObject(info.hProcess, int(seconds * 1000)) != 0:
        print(f"pid {info.dwProcessId} did not leave in {seconds} s: ending it")
        kernel32.TerminateProcess(info.hProcess, 1)
        kernel32.WaitForSingleObject(info.hProcess, 5000)
    kernel32.CloseHandle(info.hProcess)
    kernel32.CloseHandle(info.hThread)


class Copy:
    """The copy of the program on the hidden desktop, and the programs that give its panels something to show."""

    def __init__(self, exe, data, notes):
        self.exe, self.data = exe, data
        self.desktop = user32.CreateDesktopW(DESKTOP, None, None, 0, GENERIC_ALL, None)
        if not self.desktop:
            raise OSError(ctypes.get_last_error(), "CreateDesktop failed")
        previous = os.environ.get("ULTRAWINBAR_DATA_DIR")
        os.environ["ULTRAWINBAR_DATA_DIR"] = str(data)
        try:
            self.info = spawn(exe, f"--automation {NAME}", DESKTOP, exe.parent)
        finally:
            if previous is None:
                os.environ.pop("ULTRAWINBAR_DATA_DIR", None)
            else:
                os.environ["ULTRAWINBAR_DATA_DIR"] = previous
        self.pid = self.info.dwProcessId
        self.apps = []
        self.notes = notes

    def start_apps(self):
        for exe, arguments, _ in APPS:
            if not exe.exists():
                print("no", exe)
                continue
            self.apps.append(spawn(exe, arguments.replace("{notes}", str(self.notes)), DESKTOP, exe.parent))

    def alive(self):
        code = wt.DWORD()
        return kernel32.GetExitCodeProcess(self.info.hProcess, ctypes.byref(code)) and code.value == STILL_ACTIVE

    def stop(self, seconds=20):
        for app in self.apps:
            kernel32.TerminateProcess(app.hProcess, 0)  # our own children, by their handles
            kernel32.WaitForSingleObject(app.hProcess, 3000)
            kernel32.CloseHandle(app.hProcess)
            kernel32.CloseHandle(app.hThread)
        finish(self.info, seconds)
        user32.CloseDesktop(self.desktop)


class Pipe:
    """A line of JSON in, a line of JSON out."""

    def __init__(self, copy, timeout=90):
        end = time.time() + timeout
        refused = copy.data / "automation-refused.txt"
        while True:
            if refused.exists():
                raise RuntimeError("the copy refused to start: " + refused.read_text())
            if not copy.alive():
                raise RuntimeError("the copy ended before its pipe opened")
            try:
                self.f = open(PIPE, "r+b", buffering=0)
                return
            except OSError:
                if time.time() > end:
                    raise
                time.sleep(0.5)

    def call(self, **command):
        self.f.write((json.dumps(command) + "\n").encode())
        line = self.f.readline()
        if not line:
            raise RuntimeError("the pipe closed")
        reply = json.loads(line)
        if not reply["ok"]:
            raise RuntimeError(f"{command['cmd']}: {reply['error']}")
        return reply["result"]

    def try_call(self, **command):
        try:
            return self.call(**command)
        except RuntimeError as error:
            return str(error)


def rect_of(pipe, window_id):
    shown = next(w for w in pipe.call(cmd="windows") if w["id"] == window_id)
    return [shown["left"], shown["top"], shown["width"], shown["height"]]


def shoot(pipe, layout, name, window_id, settle=1.5, **extra):
    """A picture of a window by its id, and where the window stood on the screen."""
    time.sleep(settle)
    result = pipe.call(cmd="capture", window=window_id, name=name, **extra)
    layout[name] = rect_of(pipe, window_id)
    print("capture", name, result["width"], "x", result["height"])


def free_area(layout):
    """What the four panels leave free: the place of the calendar, as it fills the work area on a screen of its own."""
    left = layout["panel-left"][0] + layout["panel-left"][2]
    top = layout["panel-top"][1] + layout["panel-top"][3]
    right = layout["panel-right"][0]
    bottom = layout["panel-bottom"][1]
    return [left, top, right - left, bottom - top]


# The day whose column of details holds the most that fits the window, and the day whose month is shown up close.
RICH_DAY = "2030-06-01"
GRID_DAY = "2026-12-05"


def closeups(pipe, free):
    """The calendar up close: the column of details of a rich day, the grid of a month, and the settings of the calendar alone."""
    opened = pipe.call(cmd="open-calendar", date=RICH_DAY)
    pipe.call(cmd="place", window=opened["window"], rect=free)
    time.sleep(2.5)
    print("capture times", pipe.call(cmd="capture", window=opened["window"], element="Details", name="times", scale=2))
    opened = pipe.call(cmd="open-calendar", date=GRID_DAY)
    for attempt in range(8):  # the grid of another month is made again after the day is shown
        time.sleep(1.5)
        cells = pipe.try_call(cmd="capture", window=opened["window"], element="WeekRowsPanel", name="cells", scale=3)
        if isinstance(cells, dict):
            break
        print("capture cells:", cells)
    print("capture cells", cells)
    place = pipe.call(cmd="open-calendar-settings")
    pipe.call(cmd="capture", window=place["window"], name="calendar-place-big", scale=2)
    pipe.call(cmd="close", window=place["window"])
    pipe.call(cmd="close", window=opened["window"])


def scenario(pipe, out):
    """The pictures of one language: the four panels, the clocks, the calendar and the places where it is set up."""
    print("ping:", pipe.call(cmd="ping"))
    time.sleep(8)  # the panels settle, the clock fills in, the programs on the desktop get their buttons
    windows = pipe.call(cmd="windows")
    (out / "windows.json").write_text(json.dumps(windows, indent=1))
    panels = [w for w in windows if w["edge"]]
    layout = {"screen": [0, 0, 1920, 1080]}
    for w in panels:
        edge = w["edge"].lower()
        shoot(pipe, layout, "panel-" + edge, w["id"], settle=0)
        for element, name in (("Clock", "clock"), ("NotifyIconList", "tray")):
            result = pipe.try_call(cmd="capture", window=w["id"], element=element, name=f"{name}-{edge}", scale=3)
            if isinstance(result, dict):
                print("capture", element, "in", edge, result["width"], "x", result["height"])

    free = free_area(layout)
    opened = pipe.call(cmd="open-calendar")
    pipe.call(cmd="place", window=opened["window"], rect=free)
    shoot(pipe, layout, "calendar", opened["window"], settle=2.5)  # the grid and the days around it are made
    opened = pipe.call(cmd="open-calendar", date="2026-12-05")
    pipe.call(cmd="place", window=opened["window"], rect=free)
    shoot(pipe, layout, "calendar-hanukkah", opened["window"], settle=1.5)
    place = pipe.call(cmd="open-calendar-settings")
    shoot(pipe, layout, "calendar-place", place["window"], settle=2)
    pipe.call(cmd="close", window=place["window"])
    pipe.call(cmd="close", window=opened["window"])

    # The settings window magnified and alone, for the close-ups: its tall tab (the zones) and its short one (one tick) have each a height of their own.
    for name, tabs, height in (("settings-zones", ["notification_area", "zones_tab"], 620), ("settings-date", ["notification_area", "hebrew_date_tab"], 380)):
        settings = pipe.call(cmd="open-settings", path=tabs)
        pipe.call(cmd="place", window=settings["window"], rect=free, center=True)
        shoot(pipe, layout, name, settings["window"], settle=1.5)
        left, top, width, _ = layout[name]
        pipe.call(cmd="place", window=settings["window"], rect=[left, top, width, height])
        time.sleep(1)
        pipe.call(cmd="capture", window=settings["window"], name=name + "-big", scale=2)
    pipe.call(cmd="close", window=settings["window"])
    closeups(pipe, free)
    (out / "layout.json").write_text(json.dumps(layout, indent=1))


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--lang", choices=sorted(LANGUAGES), required=True)
    parser.add_argument("--theme", choices=sorted(THEMES), required=True)
    parser.add_argument("--exe", type=pathlib.Path, default=default_exe())
    parser.add_argument("--out", type=pathlib.Path, default=pathlib.Path(__file__).resolve().parents[2] / "obj" / "screenshots" / "gallery")
    parser.add_argument("--keep", action="store_true", help="keep the data folder of the copy")
    options = parser.parse_args()

    options.out = options.out.resolve()  # the copy runs from its own folder: a relative path would be read from there
    out = options.out / options.lang / options.theme / "raw"
    data = options.out / f"data-{options.lang}-{options.theme}"
    shutil.rmtree(data, ignore_errors=True)
    shutil.rmtree(out, ignore_errors=True)
    data.mkdir(parents=True)
    out.mkdir(parents=True)
    notes = data / "Shabbat times.txt"
    notes.write_text("Candle lighting\nHavdalah\n", encoding="utf-8")
    (data / "UltraWinBar.settings.json").write_text(json.dumps(settings_for(options.lang, options.theme), indent=2, ensure_ascii=False), encoding="utf-8")

    copy = Copy(options.exe, data, notes)
    print(f"the copy ({options.lang}, {options.theme}) runs on desktop {DESKTOP}, pid {copy.pid}")
    status = 0
    try:
        copy.start_apps()
        pipe = Pipe(copy)
        scenario(pipe, out)
        pipe.try_call(cmd="quit")
    except Exception as error:  # the report is the point: print it, then clean up
        print("FAILED:", error)
        status = 1
    finally:
        copy.stop()
    captures = data / "captures"
    if captures.exists():
        for picture in captures.glob("*.png"):
            shutil.copy2(picture, out / picture.name)
        print("pictures:", ", ".join(sorted(p.name for p in out.glob("*.png"))))
    if status and (data / "Logs").exists():
        logs = sorted((data / "Logs").glob("*.log"))
        if logs:
            print("--- tail of", logs[-1].name)
            print("".join(logs[-1].read_text(errors="replace").splitlines(True)[-40:]))
    if not options.keep:
        shutil.rmtree(data, ignore_errors=True)
    return status


if __name__ == "__main__":
    sys.exit(main())
