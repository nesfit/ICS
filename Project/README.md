# ICS projekt: půjčovna vybavení

## Stručně
- **Téma:** aplikace pro půjčovnu vybavení (kola, stany, lyže, nářadí...).
- **Tým:** 5 členů, 100 bodů, tři fáze.
- **Architektura:** Clean Architecture tak, jak ji učíme. N-tier není přípustný.
- **Technologie:** .NET 11, MAUI, SQLite, Entity Framework Core (Code First). Aplikace musí běžet na **Windows**, ostatní platformy jsou dobrovolné.
- **Vzor:** složka `2-clean-services` v ukázkové aplikaci [CookBook](https://github.com/nesfit/ICS_IW5_CookBook).

| Fáze | Odevzdáváte | Termín | Body |
|---|---|---|---|
| [1](#fáze-1-doména) | doménu a její testy | 14. 3. 2027 | 20 |
| [2](#fáze-2-aplikační-vrstva-a-infrastruktura) | aplikační vrstvu, databázi a jejich testy | 11. 4. 2027 | 30 |
| [3](#fáze-3-maui-a-obhajoba) | aplikaci v MAUI a obhajobu | 16. 5. 2027 | 50 |

Odevzdává se vždy do 23:59. Obhajoby jsou 24.–28. 5., opakované 7.–11. 6. 2027. Pro 49 a více bodů musíte mít v každé fázi alespoň 1 bod a projekt úspěšně obhájit.

---

## Téma

Půjčovna eviduje jednotlivé kusy vybavení. Uživatel si vybere jeden nebo více kusů, určí termín a vytvoří výpůjčku. Kusy pak vrací, klidně každý jindy.

Výpůjčka obsahuje více kusů a stejný kus se během času objeví ve více výpůjčkách. Je to **vazba M:N** a má vlastní údaje, například datum vrácení. Musí proto mít v doméně i v databázi vlastní entitu.

### Data

| Pojem | Povinné údaje | Volitelné údaje |
|---|---|---|
| **Vybavení** (jeden kus) | název, inventární číslo, kategorie, zda je vyřazené | popis, obrázek |
| **Kategorie** | název | popis |
| **Uživatel** | uživatelské jméno, e-mail | jméno, příjmení |
| **Výpůjčka** | uživatel, první a poslední den, seznam kusů | poznámka |
| **Kus ve výpůjčce** | výpůjčka, vybavení, datum vrácení (dokud není vrácen, je prázdné) | stav při vrácení |

**Volitelný údaj** aplikace mít musí, ale uživatel ho nemusí vyplnit. U obrázku stačí uložit jeho adresu.

Rozmyslete si, co ukládat a co spočítat. Je potřeba ukládat stav výpůjčky, když znáte data vrácení?

### Povinná pravidla

1. Výpůjčka obsahuje 1 až 5 kusů a každý kus nejvýše jednou.
2. Výpůjčka trvá 1 až 14 dní. První i poslední den se počítají. První den nesmí být v minulosti.
3. Stejný kus nesmí být ve dvou výpůjčkách, jejichž termíny se překrývají. Vrácený kus už termín neblokuje. Kus, který nebyl vrácen včas, nejde přidat do žádné další výpůjčky, dokud se nevrátí. Dříve vytvořené výpůjčky s ním zůstávají platné.
4. Vyřazený kus nejde přidat do výpůjčky. Dříve vytvořené výpůjčky s ním zůstávají platné.
5. Vrátit jde jen kus, který ještě vrácený není, a nejdříve první den výpůjčky. Výpůjčka je uzavřená, když jsou vrácené všechny její kusy.
6. Uživatel má nejvýše 5 neuzavřených výpůjček.
7. Změnit nebo smazat jde jen výpůjčka, která ještě nezačala. Začíná už svým prvním dnem, takže výpůjčku od dneška změnit nejde.
8. Inventární číslo a uživatelské jméno jsou jedinečné.

### Stavy výpůjčky

| Stav | Kdy |
|---|---|
| plánovaná | první den ještě nenastal |
| probíhající | první den už nastal, poslední neskončil a něco není vrácené |
| po termínu | poslední den už uplynul a něco není vrácené |
| uzavřená | všechny kusy jsou vrácené |

### Vlastní pravidla

Přidejte **alespoň tři vlastní pravidla**. Kontrola, že text není prázdný, se nepočítá. Inspirace: záloha podle kategorie, pokuta za pozdní vrácení, servis po určitém počtu výpůjček, vybavení jen pro ověřené uživatele.

Všechna pravidla popište v `docs/rules.md`: znění, kde v kódu se kontroluje a který test ho ověřuje.

Některá pravidla ověří výpůjčka sama, jiná potřebují znát i ostatní data. Rozhodněte, do které vrstvy které patří. Budeme se na to ptát u obhajoby.

---

## Architektura

Řešení má alespoň čtyři projekty a k nim projekty s testy:

| Projekt | Obsah | Smí odkazovat na |
|---|---|---|
| **Domain** | entity, value objecty, agregáty, pravidla, chyby | nic |
| **Application** | služby pro jednotlivé operace, rozhraní repozitářů, požadavky a odpovědi | Domain |
| **Infrastructure** | EF Core, repozitáře, migrace | Application, Domain |
| **Presentation** | MAUI, view modely, obrazovky | Application, na Infrastructure jen kvůli registraci služeb při startu |

Všechny závislosti míří k doméně. Doména nezná databázi, UI ani žádný framework.

- **N-tier (UI → BL → DAL), kde logika závisí na databázové vrstvě, není přípustný.** Totéž platí pro řešení s jediným projektem.
- **Aplikační vrstva smí používat EF Core, ale jen přes rozhraní kontextu**, jako `ICookBookDbContext` ve složce `2-clean-services`. Rozhraní je v `Application`, implementuje ho kontext v `Infrastructure`.
  - **Čtení:** služba se ptá přes toto rozhraní a vybírá z databáze rovnou odpovědi (DTO).
  - **Změny:** agregát načte repozitář, změní ho metoda domény a služba nakonec zavolá `SaveChangesAsync`.
  - Třída kontextu, konfigurace entit, migrace a balíček pro konkrétní databázi (SQLite) patří jen do `Infrastructure`.
- **Jinou architekturu musí předem schválit garant předmětu.** Napište na [pluskal@vut.cz](mailto:pluskal@vut.cz) ještě před odevzdáním 1. fáze a odpověď uložte do `docs`.
- MediatR, CQRS, doménové události a silně typovaná id (složka `3-clean`) jsou dobrovolné rozšíření. Použijte je, jen když umíte vysvětlit, co vám přinesly.

---

## Fáze 1: doména

Odevzdáváte projekt `Domain` a jeho testy. **Databázi ani UI zatím nepotřebujete.**

**Požadavky**
- Entity, value objecty a agregáty pro celé téma včetně vazby M:N.
- Stav objektů mění jen metody, které hlídají pravidla. Žádné veřejné settery ani veřejný `List`.
- Očekávaná chyba se vrací jako `Result`, ne jako výjimka.
- Testy každého pravidla, které hlídá doména: platný i neplatný případ.
- `docs/rules.md` se všemi pravidly. Pravidla, která potřebují databázi, zde jen popište, naprogramujete je ve 2. fázi.
- Wireframy povinných obrazovek v `docs` (png, svg nebo pdf). Wireframe je jednoduchý náčrt obrazovky: pole, tlačítka, seznamy a co je kde. Nejsou závazné, pomohou vám najít chybějící data.
- Založený projekt v Azure DevOps a podaná žádost o CI, viz [Azure DevOps](#azure-devops).

| Hodnotíme | Body (orientačně) |
|---|---|
| Návrh domény: entity, vazby, agregáty, úplnost vůči zadání | 6 |
| Pravidla: jsou v doméně a nejdou obejít | 5 |
| Testy domény | 4 |
| Value objecty a chyby pomocí `Result` | 2 |
| Wireframy | 2 |
| Práce s Gitem | 1 |

Přednášky: L02 (OOP), L03 (architektury a doména), L04 (testy, SOLID a CI).

---

## Fáze 2: aplikační vrstva a infrastruktura

Odevzdáváte projekty `Application` a `Infrastructure`. UI ještě nemáte, proto funkčnost ověřují testy.

**Požadavky**
- Metoda služby pro každou operaci, kterou budou potřebovat obrazovky.
- Z aplikační vrstvy vycházejí odpovědi (DTO), nikdy entity.
- Rozhraní repozitářů v `Application`, jejich implementace v `Infrastructure`.
- Pravidla, která potřebují data z databáze.
- EF Core Code First a migrace. Vazba M:N má vlastní tabulku s vlastními údaji.
- **Filtrování, vyhledávání a řazení probíhá v databázi.** Nesmíte načíst celou tabulku a filtrovat ji v paměti.
- Testy služeb proti skutečné databázi SQLite.
- ER diagram v `docs` vygenerovaný z kódu. Ručně kreslený neuznáme.
- CI v Azure DevOps, které projekt přeloží, spustí testy a zveřejní jejich výsledky.

| Hodnotíme | Body (orientačně) |
|---|---|
| Filtrování, vyhledávání a řazení v databázi | 5 |
| Testy aplikační vrstvy a databáze | 5 |
| Repozitáře, konfigurace EF Core a migrace | 5 |
| Služby aplikační vrstvy | 4 |
| CI: překlad a zveřejněné výsledky testů | 4 |
| Odpovědi, mapování a zapouzdření entit | 3 |
| Čistota kódu | 3 |
| ER diagram | 1 |
| Neopravené připomínky z 1. fáze | až −10 |

Přednášky: L04 (testy služeb, CI), L05 (databáze a infrastruktura), L06 (LINQ a aplikační vrstva).

---

## Fáze 3: MAUI a obhajoba

Odevzdáváte hotovou aplikaci.

**Povinné obrazovky**

| Obrazovka | Co umí |
|---|---|
| Výběr uživatele | seznam uživatelů, registrace nového, přepnutí za běhu |
| Seznam vybavení | hledání podle názvu, filtr podle kategorie a dostupnosti v termínu, řazení |
| Detail vybavení | údaje a výpůjčky daného kusu |
| Formulář vybavení | přidání, úprava, vyřazení, smazání kusu bez výpůjček |
| Seznam výpůjček | výpůjčky vybraného uživatele, filtr podle [stavu](#stavy-výpůjčky) a termínu, řazení |
| Detail výpůjčky | vypůjčené kusy a jejich vracení |
| Formulář výpůjčky | vytvoření, změna termínu a kusů, smazání |

Kategorie stačí naplnit počátečními daty. Jejich správa je rozšíření.

**Požadavky**
- MVVM a data binding. View modely volají jen aplikační vrstvu. Smí vytvořit value object do požadavku, s entitami nepracují.
- Porušené pravidlo aplikace oznámí srozumitelnou zprávou. Nespadne ani nezamrzne.
- Data zůstanou uložená po restartu. Změny z jiné spuštěné instance se projeví nejpozději po obnovení seznamu.
- Aplikace běží na Windows. Na jiném systému ji opravující nespouští.
- Přihlašování heslem nedělejte.

| Hodnotíme | Body (orientačně) |
|---|---|
| Funkčnost povinných obrazovek | 15 |
| View modely a data binding | 10 |
| Obhajoba | 10 |
| Validace a zobrazení chyb | 5 |
| Ovládání a vzhled | 5 |
| Architektura a čistota celého řešení | 5 |
| Neopravené připomínky z 2. fáze | až −10 |

Přednášky: L07 (MVVM), L08 a L09 (MAUI).

### Obhajoba

1. Předvedete aplikaci.
2. Odpovídáte na otázky ke kódu. Odpovídá náhodně vybraný člen, takže každý musí rozumět všem vrstvám.
3. Shrneme hodnocení.

Když nepředvedete základní funkce, má obhajoba 0 bodů.

---

## Rozšíření (bonusové body)

Bonus dostane jen rozšíření, které je hotové, otestované a popsané v `README.md` projektu.

- správa kategorií, statistiky vypůjčení, ceník a pokuty, hodnocení vybavení;
- testy view modelů;
- techniky ze složky `3-clean`;
- plánování v Azure Boards, práce přes pull requesty s review.

Nejdřív dokončete povinnou část.

---

## Jak si rozdělit práci

Nedělte se podle vrstev. Kdo píše jen UI, neobhájí doménu. Každý si vezme část funkcí a projde s ní všemi fázemi:

| Člen | Oblast |
|---|---|
| 1 | vybavení: přidání, úprava, vyřazení |
| 2 | hledání, filtry, dostupnost, kategorie |
| 3 | uživatelé a jejich limity, výběr uživatele |
| 4 | vytvoření a změna výpůjčky |
| 5 | vracení, uzavření výpůjčky, seznam výpůjček |

Společné věci (`Result`, databáze, CI, navigace) si rozdělte zvlášť. Pokud členové nepřispěli stejně, přidejte do kořene `ROZDELENI.txt` s loginy a poměrem bodů. Bez něj dělíme body rovnoměrně.

---

## Odevzdání a hodnocení

- Hodnotíme poslední commit ve větvi `main` nebo `master` před termínem. Označte ho tagem `review1`, `review2` nebo `review3`. Když tag chybí nebo ukazuje jinam, platí poslední commit před termínem.
- Z historie musí být vidět postupná práce celého týmu.
- **Body za jednotlivé oblasti uvnitř fáze jsou orientační, o výsledku vždy rozhoduje opravující.** Pevné je jen maximum za celou fázi.
- Návrh hodnocení připraví automatická kontrola s pomocí AI podle oblastí uvedených u fází. **Každé hodnocení projde a potvrdí vyučující.**
- Připomínky najdete v pull requestu ve svém repozitáři. S hodnocením můžete nesouhlasit, odpovězte přímo u připomínky.
- Hodnocení 1. a 2. fáze dostanete do 14 dnů.

### Převzatý kód

- Knihovny z NuGetu můžete používat libovolné.
- Kód z CookBooku, z internetu i od AI můžete převzít, když uvedete zdroj, dodržíte licenci a umíte ho vysvětlit.
- Společné třídy z CookBooku, například `Result` a `Error`, převzít můžete. Doménu půjčovny musíte navrhnout sami.
- CookBook má licenci GPL-3.0. Když projekt s jeho kódem zveřejníte, musí mít stejnou licenci.
- Kód jiných týmů převzít nesmíte.

### Konvence

- Identifikátory, komentáře a commity pište anglicky.
- Dohodněte se na společném `.editorconfig`. Pro commity doporučujeme [Conventional Commits](https://www.conventionalcommits.org/).
- Do Gitu nepatří `bin`, `obj`, nastavení IDE ani soubor databáze.

---

## Azure DevOps

> :warning: Organizaci založte pod **VUT loginem**, ne pod soukromým účtem Microsoft. Do organizace pod soukromým účtem se nedostaneme, museli byste ji založit znovu a chyba se penalizuje.

1. Organizaci pojmenujte `ics-2027-xlogin00` (login vedoucího týmu) a projekt `project`. Adresa pak je `https://dev.azure.com/ics-2027-xlogin00/project`.
2. Jako **Work item process** zvolte **Scrum** nebo **Basic**.
3. Přidejte všechny členy týmu.
4. Jako posledního přidejte **uciteliw5@vutbr.cz** s oprávněním **Stakeholder**.
5. Stejný účet přidejte v nastavení organizace do skupiny **Project Collection Administrators**.

**CI:** překlad a testy se spouští po pushi do libovolné větve. Použijte připravenou šablonu [azure-pipelines.yml](azure-pipelines.yml), zkopírujte ji do kořene svého repozitáře. Nové organizace musí o bezplatné spouštění CI požádat formulářem a schválení může trvat i několik dní. Požádejte proto už v 1. fázi.

Návody: [přidání členů](https://learn.microsoft.com/azure/devops/organizations/accounts/add-organization-users), [Azure Pipelines pro .NET](https://learn.microsoft.com/azure/devops/pipelines/ecosystems/dotnet-core), [Scrum v Azure Boards](https://learn.microsoft.com/azure/devops/boards/work-items/guidance/scrum-process-workflow).

---

## Časté chyby

- Veřejné settery a veřejný `List`: pravidla jde obejít.
- Pravidlo ve view modelu: další obrazovka na něj zapomene.
- Začátek od databázových tabulek místo od pravidel.
- Filtrování v paměti po načtení celé tabulky.
- Vazba M:N bez vlastní entity: není kam uložit datum vrácení.
- Test, který jen ověří, že metoda nespadla.
- CI nastavené poslední den před odevzdáním.
