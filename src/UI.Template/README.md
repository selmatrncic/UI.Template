# DemoShop Automation

Tento projekt obsahuje stabilizovanou sadu automatizovaných testů pro elektronický obchod, postavenou na technologiích **C#, Selenium WebDriver a NUnit**.

---

##  Stav projektu při převzetí
- Po otevření projektu a prvním spuštění byly nefunkční 3 existující automatické testy:
  - `ExampleTest` – ověřuje základní funkčnost domovské stránky a navigaci.
  - `CardTest` – kontroluje přidávání produktů do košíku a správné zobrazení ceny.
  - `ProductParametersTest` – ověřuje konzistenci dat produktů mezi admin panelem a e-shopem.
- Všechny tyto testy byly opraveny a stabilizovány tak, aby správně ověřovaly funkčnost klíčových částí aplikace.

---

##  Rozšíření testovací sady
Projekt je rozšířen o nové testovací scénáře (TC3 a TC4):

- **TC3 – Přidání a ověření produktu v Admin panelu:**  
  Test vyplňuje všechny údaje nového produktu (Name, Category, Price, Stock, Image) a kontroluje správné vyplnění polí.  
  >Poznámka: Po vyplnění údajů produktu a přechodu na „Add product“ se formulář resetuje a produkt se zatím nepropíše do e-shopu. Test skutečně ověřuje správné vyplnění polí před tímto krokem. Domnívám se, že příčina je v omezeních frontend logiky demo aplikace..

- **TC4 – Průchod košíkem a nákup zboží**  
  Test provádí kompletní end-to-end průchod košíkem a platbu přes PayPal.  
  Pro účely testu byla použita existující data z kategorie "Cameras" (první dostupný produkt), aby bylo možné ověřit funkčnost nákupního procesu i přes neúplné dokončení TC3.  
  Po opravě TC3 lze TC4 upravit tak, aby využíval konkrétně nově přidaný produkt "Camera M25".

---

* Vypracovala: Selma Trnčić*  
* Datum: 6. února 2026*

