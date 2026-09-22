"""
Desktop wrapper for Student Management System
Starts the ASP.NET app (Kestrel) and shows it in a native window via pywebview.
Requires: pip install pywebview requests
Build to exe: pyinstaller --noconfirm --windowed --name StudentManagement --add-data "D:/publish;webapp" launcher.py
"""
import os, sys, subprocess, time, threading, socket
import requests

BASE_URL = "http://127.0.0.1:5000"
WEBAPP_DIR = "webapp"  # bundled publish folder (D:/publish contents) when frozen; fallback to D:/publish in dev

def get_base_dir():
    # pyinstaller frozen: sys._MEIPASS, else script dir
    if getattr(sys, 'frozen', False) and hasattr(sys, '_MEIPASS'):
        return sys._MEIPASS
    return os.path.dirname(os.path.abspath(__file__))

def get_webapp_dir():
    base = get_base_dir()
    # try bundled webapp next to exe/script
    cand = os.path.join(base, WEBAPP_DIR)
    if os.path.exists(os.path.join(cand, "Student Management Student.dll")):
        return cand
    # fallback: dev publish location
    if os.path.exists(r"D:\publish\Student Management Student.dll"):
        return r"D:\publish"
    # last: repo publish output
    alt = os.path.join(base, "Student Management Student", "bin", "Release", "net8.0", "publish")
    if os.path.exists(os.path.join(alt, "Student Management Student.dll")):
        return alt
    return cand

def wait_for_server(url, timeout=20):
    deadline = time.time() + timeout
    while time.time() < deadline:
        try:
            r = requests.get(url, timeout=2)
            if r.status_code in (200, 302, 301, 401, 302):
                return True
        except: pass
        time.sleep(0.5)
    return False

def start_webapp():
    web_dir = get_webapp_dir()
    exe = os.path.join(web_dir, "Student Management Student.exe")
    dll = os.path.join(web_dir, "Student Management Student.dll")
    env = os.environ.copy()
    env["SMS_SELF_HOSTED"] = "1"  # disables HttpsRedirection:Program.cs:104
    env["ASPNETCORE_ENVIRONMENT"] = "Production"
    if os.path.exists(exe):
        cmd = [exe, f"--urls={BASE_URL}"]
    elif os.path.exists(dll):
        # requires dotnet runtime on target; for single-file publish use exe instead
        cmd = ["dotnet", dll, f"--urls={BASE_URL}"]
    else:
        raise FileNotFoundError(f"Web app not found in {web_dir}. Publish first: dotnet publish -c Release -o D:/publish")
    print(f"Starting web app from {web_dir}")
    # CREATE_NO_WINDOW on Windows
    creationflags = 0x08000000 if os.name == "nt" else 0
    proc = subprocess.Popen(cmd, cwd=web_dir, env=env, creationflags=creationflags)
    return proc

def main():
    import webview
    proc = start_webapp()
    if not wait_for_server(BASE_URL, 20):
        print("Server failed to start")
        try: proc.kill()
        except: pass
        sys.exit(1)

    # pywebview window - looks like a real desktop app (no browser chrome)
    window = webview.create_window("Student Management System", BASE_URL, width=1280, height=800, min_size=(1024, 600))
    def on_closed():
        try:
            if proc and proc.poll() is None:
                proc.terminate()
                try: proc.wait(timeout=3)
                except: proc.kill()
        except: pass
    window.events.closing += on_closed
    webview.start()  # blocks until window closed
    on_closed()

if __name__ == "__main__":
    main()
