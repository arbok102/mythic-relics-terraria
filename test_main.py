import unittest
from main import hello

class SmokeTest(unittest.TestCase):
    def test_hello(self):
        self.assertEqual(hello("Arbok"), "Olá, Arbok!")
