"""Exercise the production C# core, not a Python reimplementation. No external test packages."""
from pathlib import Path
import os
import re
import subprocess
import unittest

ROOT = Path(__file__).resolve().parent
TML = Path(os.environ.get("TMLPath", r"E:\jogos\steamapps\common\tModLoader"))
DLL = ROOT / "Tests/CoreTests/bin/Debug/net8.0/CoreTests.dll"


class RelicCoreTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        result = subprocess.run(
            ["dotnet", "build", str(ROOT / "Tests/CoreTests/CoreTests.csproj"), "--nologo"],
            cwd=ROOT, text=True, capture_output=True, timeout=120,
        )
        if result.returncode:
            raise RuntimeError(result.stdout + result.stderr)


def make_test(name):
    def test(self):
        result = subprocess.run(
            [str(TML / "dotnet/dotnet.exe"), str(DLL), name],
            cwd=ROOT, text=True, capture_output=True, timeout=30,
        )
        self.assertEqual(result.returncode, 0, result.stdout + result.stderr)
        self.assertIn("PASS " + name, result.stdout)
    return test


source = (ROOT / "Tests/CoreTests/Program.cs").read_text(encoding="utf-8")
for case in sorted(set(re.findall(r'\["([a-z0-9_]+)"\]\s*=', source))):
    setattr(RelicCoreTests, "test_" + case, make_test(case))
