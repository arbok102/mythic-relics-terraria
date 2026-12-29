"""Verify supplied-art mappings and the actual packaged PNG inputs without graphics dependencies."""
from pathlib import Path
import csv
import hashlib
import json
import struct
import unittest
import zlib

ROOT = Path(__file__).resolve().parent

def rgba_png(path):
    data = path.read_bytes()
    assert data[:8] == b"\x89PNG\r\n\x1a\n"
    width, height, depth, color, compression, filtering, interlace = struct.unpack(">IIBBBBB", data[16:29])
    assert depth == 8 and color in (2, 6) and compression == filtering == interlace == 0
    packed = bytearray(); offset = 8
    while offset < len(data):
        length = struct.unpack(">I", data[offset:offset+4])[0]
        kind = data[offset+4:offset+8]; value = data[offset+8:offset+8+length]
        assert zlib.crc32(kind+value) & 0xffffffff == struct.unpack(">I",data[offset+8+length:offset+12+length])[0]
        if kind == b"IDAT": packed.extend(value)
        offset += 12 + length
    decoded = zlib.decompress(packed); bpp = 4 if color == 6 else 3; stride = width*bpp
    assert len(decoded) == (stride+1)*height
    result = bytearray(); prior = bytearray(stride)
    for y in range(height):
        kind = decoded[y*(stride+1)]; row = bytearray(decoded[y*(stride+1)+1:(y+1)*(stride+1)])
        assert kind <= 4
        for i in range(stride):
            a = row[i-bpp] if i >= bpp else 0; b = prior[i]; c = prior[i-bpp] if i >= bpp else 0
            if kind == 1: predictor = a
            elif kind == 2: predictor = b
            elif kind == 3: predictor = (a+b)//2
            elif kind == 4:
                p = a+b-c; distances = (abs(p-a), abs(p-b), abs(p-c))
                predictor = a if distances[0] <= min(distances[1:]) else b if distances[1] <= distances[2] else c
            else: predictor = 0
            row[i] = (row[i]+predictor) & 255
        if bpp == 4: result.extend(row)
        else:
            for i in range(0, len(row), 3): result.extend((*row[i:i+3], 255))
        prior = row
    return width, height, result

class RelicArtTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        with (ROOT/"Documentation/relic-art-order.tsv").open(encoding="utf-8") as stream:
            cls.order = list(csv.DictReader(stream,delimiter="\t"))
        cls.manifest = json.loads((ROOT/"Documentation/relic-art-manifest.json").read_text(encoding="utf-8-sig"))

    def test_number_mapping_preserves_item_keys(self):
        self.assertEqual([int(row["number"]) for row in self.order],list(range(1,129)))
        runtime = json.loads((ROOT/"Documentation/catalog-runtime.json").read_text(encoding="utf-8"))
        self.assertEqual({row["key"] for row in self.order if row["status"]=="active"},{row["id"] for row in runtime})
        anchors = {1:"HermesBoots",2:"GiantHeart",4:"ReinforcedIcarusWings",9:"MerlinRobe",23:"NjordRing",24:"PhoenixFeather",46:"HerculesCuirass",64:"GilgameshBelt",81:"LokiCrown",83:"BaldurShield",84:"TartarusSeed",90:"IcarusWings",109:"TritonTrident",110:"TempestAuthority",127:"KnowledgeAuthority",128:"DivineSpark"}
        for number,key in anchors.items(): self.assertEqual(self.order[number-1]["key"],key)
        self.assertTrue(all(row["status"] == "active" for row in self.order))
        self.assertEqual(len(json.loads((ROOT/"Documentation/fusions.json").read_text(encoding="utf-8"))),18)

    def test_all_pngs_have_transparency_and_no_label_band(self):
        for art in self.manifest["entries"]:
            with self.subTest(number=art["number"],key=art["key"]):
                width,height,pixels = rgba_png(ROOT/"MythicRelicsTerraria/Assets/Relics"/(art["key"]+".png"))
                self.assertEqual((width,height),(48,48))
                self.assertEqual(set(pixels[3::4]),{0,255})
                self.assertEqual(sum(a==255 for a in pixels[3::4]),art["opaque_pixels"])
                self.assertGreaterEqual(art["opaque_pixels"],80)
                for y in range(height):
                    for x in range(width):
                        if x<2 or x>=46 or y<2 or y>=46:self.assertEqual(pixels[(y*width+x)*4+3],0)
                x,y,w,h = art["source_bounds"]
                self.assertGreaterEqual(x,((art["number"]-1)%16)*220+3)
                self.assertLessEqual(y+h,((art["number"]-1)//16)*250+208)

    def test_assets_are_distinct_and_source_is_unchanged(self):
        source = ROOT/self.manifest["source"]
        self.assertEqual(hashlib.sha256(source.read_bytes()).hexdigest(),self.manifest["sha256"])
        self.assertEqual(len(self.manifest["entries"]),128)
        digests = {hashlib.sha256((ROOT/"MythicRelicsTerraria/Assets/Relics"/(row["key"]+".png")).read_bytes()).digest() for row in self.order}
        self.assertEqual(len(digests),128)
