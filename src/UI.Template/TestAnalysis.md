# Testovací analýza: demoShop
________________________________________

## 1. Prioritizace testovacích oblastí

- **Kritická (P0) – Proces nákupu (Checkout & Platba):**  
  Fokus je na platebním procesu a rekapitulaci ceny. Zahrnuje chyby při výběru platební metody, při finálním potvrzení objednávky a problémy se ztrátou položek či nesprávným výpočtem ceny v košíku.

- **Vysoká (P1) – Konzistence dat (Admin vs. E-shop):**  
  Ověření, že produkt vytvořený v administraci (TC3) se správně a okamžitě propíše do front-endu se všemi parametry (Cena, Stock).

- **Střední (P2) – Logika slevových kódů a validace:**  
  Systém obsahuje komplexní pravidla (slevy pro studenty, věkové omezení 65+, kódy jako FREESHIP8). Zde je vysoké riziko regresních chyb při budoucích úpravách.

________________________________________

## 2. Testovací techniky a úrovně

Pro zajištění kvality nově přidaných testů (TC3 a TC4) byly použity běžné testovací přístupy:

- **Validace vstupů:**  
  Testy ověřují, že aplikace správně zpracovává typické a očekávané uživatelské údaje při přidávání produktů a provádění nákupu.

- **Úrovně testování:**  
  - **Integrační testy:** Ověřují spolupráci mezi jednotlivými částmi systému, např. Admin panel a e-shop.  
  - **End-to-End (E2E) testy:** Pokrývají kompletní scénáře aplikace, od zadání dat po ověření výsledku, například přidání produktu, průchod košíkem a dokončení nákupu.

________________________________________

## 3. Strategie automatizace

Automatizace se zaměřuje na kritické **"Happy Path"** scénáře, které se budou v budoucnu často opakovat a jsou vhodné pro regresní testování.

- **Scénář TC3 – Přidání a ověření produktu:**  
  Ověřuje, že je možné přidat nový produkt v admin panelu a že se správně zobrazí v e-shopu.

- **Scénář TC4 – Průchod košíkem a nákup:**  
  Ověřuje funkčnost nákupního procesu od přidání produktu do košíku po dokončení objednávky a zobrazení potvrzení.

________________________________________

*Vypracovala: Selma Trnčić*  
*Datum: 6. února 2026*
