"""The Arbok configured unittest recipe also compiles the actual tModLoader integration."""
from pathlib import Path
import subprocess
import unittest
from tools.locale_data import load_locale

ROOT = Path(__file__).resolve().parent


class ModIntegrationBuildTests(unittest.TestCase):
    def test_mod_compiles(self):
        result = subprocess.run(
            ["dotnet", "build", str(ROOT / "MythicRelicsTerraria/MythicRelicsTerraria.csproj"),
             "-p:BuildMod=false", "--nologo"], cwd=ROOT, text=True, capture_output=True, timeout=120,
        )
        self.assertEqual(result.returncode, 0, result.stdout + result.stderr)

    def test_locale_key_parity(self):
        def keys(value, prefix=""):
            result = set()
            for key, nested in value.items():
                path = prefix + "." + key
                if isinstance(nested, dict):
                    result.update(keys(nested, path))
                else:
                    result.add(path)
                    self.assertTrue(nested.strip(), path)
            return result
        base = ROOT / "MythicRelicsTerraria/Localization"
        en = load_locale(base / "en-US.hjson")
        pt = load_locale(base / "pt-BR.hjson")
        self.assertEqual(keys(en), keys(pt))
