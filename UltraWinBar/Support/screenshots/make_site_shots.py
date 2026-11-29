"""Makes the pictures of the website in one command: every language, both color themes of the program.

For each pair it runs hidden_shots.py (a copy of the program on a desktop of its own, driven over its pipe), puts the pictures
on neon lights with compose_desktop.py, copies the WEBP files to site/src/content/shots/<language>/<theme>/ and drops the raw
pictures (they are transparent, so a viewer would show a checkerboard behind them).

usage: python make_site_shots.py [--exe PATH] [--langs en he ru] [--themes light dark]

Needs Pillow (python -m pip install pillow) and an installed UltraWinBar of the same build. Nothing on the user's desktop is
touched: the copy has its own mutex, its own settings and logs, and never writes the work area of the session.
"""
import argparse
import pathlib
import shutil
import subprocess
import sys

HERE = pathlib.Path(__file__).resolve().parent
PROJECT = HERE.parents[1]  # UltraWinBar/
REPOSITORY = PROJECT.parent
GALLERY = PROJECT / "obj" / "screenshots" / "gallery"
SITE_SHOTS = REPOSITORY / "site" / "src" / "content" / "shots"


def run(*arguments):
    subprocess.run([sys.executable, *map(str, arguments)], check=True)


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--exe", type=pathlib.Path, help="the installed UltraWinBar.exe (default: the one of the current user)")
    parser.add_argument("--langs", nargs="+", default=["en", "he", "ru"], choices=["en", "he", "ru"])
    parser.add_argument("--themes", nargs="+", default=["light", "dark"], choices=["light", "dark"])
    options = parser.parse_args()

    for lang in options.langs:
        for theme in options.themes:
            print(f"== {lang} / {theme}")
            shots = ["--lang", lang, "--theme", theme, "--out", GALLERY]
            if options.exe:
                shots += ["--exe", options.exe]
            run(HERE / "hidden_shots.py", *shots)
            folder = GALLERY / lang / theme
            run(HERE / "compose_desktop.py", folder)
            target = SITE_SHOTS / lang / theme
            target.mkdir(parents=True, exist_ok=True)
            for picture in (folder / "final").glob("*.webp"):
                shutil.copy2(picture, target / picture.name)
            shutil.rmtree(folder / "raw", ignore_errors=True)
    print("done:", SITE_SHOTS)


if __name__ == "__main__":
    main()
