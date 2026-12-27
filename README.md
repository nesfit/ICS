# Seminář C# - ICS, Organizační pokyny

---

## [FAQ - Frequently Asked Questions](https://github.com/nesfit/ICS/wiki)

---

# Kde co najdete

* [Úvodní přednáška](https://nesfit.github.io/ICS/Lectures/Lecture_00/_site/) o organizaci předmětu
* [Zadání projektu](Project/README.md)
* [CookBook](https://github.com/nesfit/ICS_IW5_CookBook) - ukázková aplikace pro ICS i IW5, vzorem pro projekt je složka `2-clean-services`
* Přednášky a cvičení v plánu semestru níže

---

# Rozvrh

## Přednášky

| Typ       | Místnost  | Čas            |
| --------- | --------- | -------------- |
| Přednáška | **D105**  | Po 17:00-18:50 |

První dva týdny (L01 a L02) přednáška pokračuje po přestávce ještě od 19:00 do 19:50. Cvičení E01 a E02 začínají až po ní.

## Cvičení
Cvičení jsou demonstrační. Vyučující píše a vysvětluje kód, vy sledujete. Každé cvičení má návod a kód po jednotlivých krocích, takže si ho můžete doma zopakovat. Kdo si chce kód zkoušet rovnou, potřebuje .NET 11 a Visual Studio 2026, Rider nebo VS Code.

| Typ                             | Místnost  | Čas            |
| ------------------------------- | --------- | -------------- |
| Dobrovolné demonstrační cvičení | **D105**  | Po 19:00-20:50 |

## Plán semestru 2026/2027

| Datum      | Typ | Vyučující           | Téma přednášky                                                                                                                                                                                                                                       |
| ---------- | --- | ------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 08.02.     | L00 | Jan Pluskal         | [Organizace předmětu](https://nesfit.github.io/ICS/Lectures/Lecture_00/_site/) ([PDF](https://nesfit.github.io/ICS/Lectures/Lecture_00/_site/slides.pdf)) |
|            | L01 | Jan Pluskal         | [Úvod do jazyka C# a platformy .NET](https://nesfit.github.io/ICS/Lectures/Lecture_01/_site/) - základní syntaxe jazyka ([PDF](https://nesfit.github.io/ICS/Lectures/Lecture_01/_site/slides.pdf))                                        |
|            | E01 | Jan Pluskal         | [Příkazová řádka pro CookBook](src/Exercise-01-CookBookCli/README.md) - práce s Visual Studio 2026, debugování a založení týmového repozitáře                                                                                                                                            |
| 15.02.     | L02 | Jan Pluskal         | [Úvod do Objektově Orientovaného Programování](https://nesfit.github.io/ICS/Lectures/Lecture_02/_site/) ([PDF](https://nesfit.github.io/ICS/Lectures/Lecture_02/_site/slides.pdf))                                                        |
|            | E02 | Jan Pluskal         | [Export a import receptů](src/Exercise-02-CookBookExport/README.md) - objektově orientované programování: rozhraní, výjimky, události |
| 22.02.     | L03 | Jan Pluskal         | [Architektury a doména](https://nesfit.github.io/ICS/Lectures/Lecture_03/_site/) ([PDF](https://nesfit.github.io/ICS/Lectures/Lecture_03/_site/slides.pdf))                                                                                            |
|            | E03 | Jan Pluskal         | [Doménový model](src/Exercise-03-Domain/README.md) - od špatného návrhu k agregátu: `Result`, value objecty, entity, testy pravidel                                                                                                                                                                                                  |
| 01.03.     | L04 | Michal Tichý (?)    | [Testy, SOLID a CI](https://nesfit.github.io/ICS/Lectures/Lecture_04/_site/) - názvy testů, fixtures a izolace v xUnit, testovatelný návrh, CI, čistý kód ([PDF](https://nesfit.github.io/ICS/Lectures/Lecture_04/_site/slides.pdf)) |
| 08.03.     | L05 | Jan Pluskal         | [Databáze a Entity Framework](https://nesfit.github.io/ICS/Lectures/Lecture_05/_site/) - persistence, základy databází a SQL, od domény k tabulkám, vazby, migrace, repozitáře ([PDF](https://nesfit.github.io/ICS/Lectures/Lecture_05/_site/slides.pdf)) |
|            | E04 | Jan Pluskal         | [Databáze](src/Exercise-04-Infrastructure/README.md) - uložení domény z E03: konfigurace, M:N, migrace, repozitář |
| 14.03.     | P01 |                     | **Odevzdání první fáze projektu**                                                                                                                                                                                                                    |
| 15.03.     | L06 | Tibor Jašek (?)     | [LINQ a aplikační vrstva](https://nesfit.github.io/ICS/Lectures/Lecture_06/_site/) - dotazy nad kolekcemi a databází, projekce, filtrování a stránkování, služby a jejich testy ([PDF](https://nesfit.github.io/ICS/Lectures/Lecture_06/_site/slides.pdf)) |
|            | E05 | Tibor Jašek (?)     | [LINQ, dotazy a aplikační vrstva](src/Exercise-05-Application/README.md) - seznam s filtrem a stránkováním, vytvoření a mazání přes službu |
| 22.03.     | L07 | Michal Mrnuštík (?) | [Model-View-ViewModel](https://nesfit.github.io/ICS/Lectures/Lecture_07/_site/) - data binding, oznamování změn, příkazy, async v uživatelském rozhraní, chyby ze služby a testy view modelů ([PDF](https://nesfit.github.io/ICS/Lectures/Lecture_07/_site/slides.pdf)) |
| 29.03.     |     |                     | *Velikonoční pondělí - výuka není*                                                                                                                                                                                                                   |
| 05.04.     | L08 | Roman Jašek (?)     | [MAUI: stránky, rozložení a navigace](https://nesfit.github.io/ICS/Lectures/Lecture_08/_site/) - XAML, layouty, seznamy, Shell a předávání parametrů ([PDF](https://nesfit.github.io/ICS/Lectures/Lecture_08/_site/slides.pdf)) |
|            | E06 | Roman Jašek (?)     | [MAUI, seznam a formulář](src/Exercise-06-Maui/README.md) - seznam s hledáním a filtrem, formulář s výběrem více položek, ošetření chyb |
| 11.04.     | P02 |                     | **Odevzdání druhé fáze projektu**                                                                                                                                                                                                                    |
| 12.04.     | L09 | Roman Jašek (?)     | [MAUI: životnost objektů a vzhled](https://nesfit.github.io/ICS/Lectures/Lecture_09/_site/) - scope a DbContext, styly a motivy, vlastní prvky, překlady ([PDF](https://nesfit.github.io/ICS/Lectures/Lecture_09/_site/slides.pdf)) |
| 19.04.     | L10 | Jan Pluskal         | [Paralelní a asynchronní programování](https://nesfit.github.io/ICS/Lectures/Lecture_10/_site/) - proces, vlákno, úloha z pohledu C# a platformy .NET ([PDF](https://nesfit.github.io/ICS/Lectures/Lecture_10/_site/slides.pdf))                                                                                     |
| 26.04.     | L11 | Jan Pluskal         | [.NET na více platformách, kontejnery a nasazení](https://nesfit.github.io/ICS/Lectures/Lecture_11/_site/) - jeden kód pro více systémů, publikování aplikace, kontejnery, Docker a .NET ([PDF](https://nesfit.github.io/ICS/Lectures/Lecture_11/_site/slides.pdf)) |
|            | E07 | Jan Pluskal         | [Takto můžete napsat projekt?!](src/Exercise-07-WholeFeature/README.md) - jedna funkce od pravidla po obrazovku, commity po krocích, kontrola před odevzdáním a otázky k obhajobě |
| 03.05.     | L12 | Martin Dybal (?)    | [Návrhové vzory](https://nesfit.github.io/ICS/Lectures/Lecture_12/_site/) - vytváření, skládání a chování objektů, Gang of Four (GoF) v kontextu C#, kdy vzor nepoužít ([PDF](https://nesfit.github.io/ICS/Lectures/Lecture_12/_site/slides.pdf)) |
| 16.05.     | P03 |                     | **Odevzdání třetí fáze projektu**                                                                                                                                                                                                                    |
| 24.-28.05. |     |                     | **Obhajoby projektu** (termíny v IS)                                                                                                                                                                                                                 |
| 07.-11.06. |     |                     | **Opakované obhajoby projektu** (termíny v IS)                                                                                                                                                                                                       |

LXY - přednáška | EXY - democvičení | P0X - projekt | (?) - vyučující zatím nepotvrzen

---

# Výuka - bodové rozdělení

| Typ výuky | Maximální bodový zisk |
| --------- | --------------------- |
| Projekt   | 100                   |

---

# Projekt
* Projekt bude vypracovaný v pětičlenném týmu. Téma, pravidla a hodnocení popisuje [zadání](Project/README.md).

| Fáze | Obsah                                   | Body |
| ---- | --------------------------------------- | ---- |
| 1    | Doména a její testy                     | 20   |
| 2    | Aplikační vrstva, infrastruktura, testy | 30   |
| 3    | Aplikace v MAUI a obhajoba              | 50   |

* Při obhajobě:
  * musí být přítomni všichni členové týmu (výjimka je řádně omluvená nepřítomnost dle studijního řádu),
  * v případě nutnosti mohou být někteří členové připojeni online; za připojení, komunikaci a případné technické potíže nese odpovědnost tým samotný (minimálně jeden člen týmu musí být fyzicky přítomný a řešit připojení),
  * obhajovat projekt bude náhodně vybraný člen týmu,
  * nemusíte chodit v obleku...
  * očekává se prezentace vaší aplikace, tj. její funkčnost dle zadání a následuje technická rozprava nad zdrojovým kódem a otázky.

---

# Nástroje používané ve cvičeních

| Nástroj                                                                                            | Typ                | Popis                                                                                                                             |
| -------------------------------------------------------------------------------------------------- | ------------------ | --------------------------------------------------------------------------------------------------------------------------------- |
| [Visual Studio 2026](https://visualstudio.microsoft.com/vs/)                                       | IDE                | Vývojové prostředí pro .NET                                                                                                       |
| [ReSharper](https://www.jetbrains.com/resharper/)                                                  | Doplněk VS         | Nástroje na lepší produktivitu, refaktorování. Studentská licence je k dispozici zdarma [zde](https://www.jetbrains.com/student/) |
| [Jetbrains Rider](https://www.jetbrains.com/rider/)                                                | IDE                | Vývojové prostředí pro .NET                                                                                                       |
| [LinqPad](https://www.linqpad.net/)                                                                 | Samostatný program | Nástroj na přístup do databáze přes Linq, SQL…                                                                                    |
| [DotPeek](https://www.jetbrains.com/decompiler/)                                                   | Samostatný program | Dekompilátor C# kódu                                                                                                              |
| [EF Core Power Tools](https://marketplace.visualstudio.com/items?itemName=ErikEJ.EFCorePowerTools) | Doplněk            | Přidává funkcionalitu k DbContext jako je např. generování ER diagramů.                                                           |

```pwsh
winget install Microsoft.DotNet.SDK.11

winget install Microsoft.VisualStudio.Community --override "--add Microsoft.VisualStudio.Workload.NetCrossPlat --add Microsoft.VisualStudio.Workload.ManagedDesktop --includeRecommended"

winget install JetBrains.Toolbox
```

---

Stačí edice Community. Studenti mají přes [Azure for Students](https://aka.ms/devtoolsforteaching) zdarma i Enterprise.

---

# Další zajímavé nástroje

| Nástroj                                                | Typ               | Popis                                                     |
| ------------------------------------------------------ | ----------------- | --------------------------------------------------------- |
| [Roslynator](https://github.com/JosefPihrt/Roslynator) | Analyzér, Doplněk | Open-source alternativa k Resharper postavená nad Roslyn. |

---

# Vyučující
* [Martin Dybal](https://www.linkedin.com/in/martin-dybal)
* [Roman Jašek](https://www.linkedin.com/in/roman-jasek-16921839) - [e-mail](mailto:roman.jasek@riganti.cz)
* [Tibor Jašek](https://www.linkedin.com/in/tibor-jašek-717a5761)
* [Michal Mrnuštík](https://www.linkedin.com/in/michal-mrnušt%C3%ADk-31050b60/)
* [Matěj Mudra](https://www.linkedin.com/in/matěj-mudra-a874461a9/)
* [Miroslav Šafář](https://www.linkedin.com/in/miroslav-safar/)
* [Michal Tichý](mailto:edu@tichymichal.net)
* [Jan Pluskal](https://www.fit.vut.cz/person/pluskal)

---

# Užitečné odkazy
* [Dokumentace .NET MAUI](https://learn.microsoft.com/dotnet/maui/)
* [Dokumentace Entity Framework Core](https://learn.microsoft.com/ef/core/)
* [R. C. Martin SOLID](https://youtu.be/TMuno5RZNeE?t=757) Bob Martin SOLID Principles of Object Oriented and Agile Design
* [Resharper features](https://www.jetbrains.com/resharper/features/) and how to use them.
* [Pro Git book](https://git-scm.com/book/en/v2)
* [LINQ explained with sketches - the eBook](https://steven-giesel.com/blogPost/8d12d9ef-c4e6-439c-9f88-46825cf35576)

---

# Užitečná literatura
* [Novinky v C#](https://learn.microsoft.com/dotnet/csharp/whats-new/)
* [C# in a Nutshell](https://www.albahari.com/nutshell/), Joseph Albahari, nejnovější vydání
* [Clean Code: A Handbook of Agile Software Craftsmanship](https://books.google.cz/books?id=hjEFCAAAQBAJ), Robert C. Martin
* [Agile Principles, Patterns, and Practices in C#](https://books.google.cz/books?id=hckt7v6g09oC), Robert C. Martin
* [C# 3.0 Design Patterns](https://books.google.cz/books?id=pD2XMZLGUAYC), Judith Bishop
* [The Art of Unit Testing](https://books.google.cz/books?id=2GRRmgEACAAJ&dq=the+art+of+unit+testing&hl=en&sa=X&ved=0ahUKEwjLhJeRx7DnAhU3AGMBHeScBisQ6AEILDAA), Roy Osherove

---

# Užitečné zdroje

aneb co sledovat, pokud se chcete dozvědět víc

* [IW5](https://github.com/nesfit/iw5) - předmět, který navazuje na ICS a pokračuje v tématu vývoje v .NET dál se zaměřením na client-server a webový vývoj

## Co se děje v .NET a co se chystá
* [.NET Conf](https://www.dotnetconf.net/) - konference, kde se představuje nová verze .NET (jednou ročně - **listopad**)
* [Microsoft Build](https://build.microsoft.com/en-US/home) - největší konference pro vývojáře od Microsoftu, hromada novinek (jednou ročně - **květen**)
* [.NET Announcements](https://github.com/dotnet/announcements) - repozitár, kam sa dá subscribnúť na notifikácie o nových veciach v .NET (a ostatných .NET frameworkoch - MAUI, ASP, EF...)
* [Themes of .NET](https://aka.ms/dotnet-product-roadmap) - .NET roadmap - podrobný přehled toho, na čem se pracuje a kdy se to plánuje

## Blogy
* [Leomaris Reyes](https://askxammy.com/author/leoreyes/) - Blog zaměřený na .NET MAUI
* [Scott Hanselman](https://www.hanselman.com/blog/) - Různorodá témata, většinou zaměrená na Microsoft technologie. Autor je zkušený speaker z řad Microsoftu.
* [Steve Gordon](https://www.stevejgordon.co.uk/) - .NET, web development, cloud, low-level stuff...
* [Jiří Činčura](https://www.tabsoverspaces.com/) - performance, Entity Framework, databázy, novinky v .NET...
* [Robert Haken](https://knowledge-base.havit.cz/) - Blazor, webový vývoj, performance

## Twitter
* @davidfowl - **David Fowler**, jeden z hlavních lidí ve vývoji .NET a ASP .NET
* @DamianEdwards - **Damian Edwards**, jeden z hlavních lidí ve vývoji .NET a ASP .NET
* @davidortinau - **David Ortinau**, jeden z hlavních lidí v .NET MAUI
* @MadsTorgersen - **Mads Torgersen**, hlavní člověk odpovědný za C#
* @JamesNK - **James Newton-King**, autor NewtonSoft.Json, pracuje na gRPC integraci v .NET, (de)serializace, performance...
* @jaredpar - **Jared Parsons**, pracuje na C# kompilátoru a návrhu jazyka
* @TheCodeTraveler - **Brandon Minnick**, píše a točí hlavně o .NET MAUI
* @troyhunt - **Troy Hunt**, záměr na bezpečnost, autor projektu https://haveibeenpwned.com
* @dotnetmeme - memes ze světa .NET (ne od Microsoftu)

## Youtube
* [Nick Chapsas](https://www.youtube.com/@nickchapsas) - novinky v .NET, performance, webový vývoj
* [James Montemagno](https://www.youtube.com/@JamesMontemagno) - novinky v .NET, .NET MAUI
* [Gerald Versluis](https://www.youtube.com/@jfversluis) - .NET MAUI
* [.NET Community Standups](https://www.youtube.com/playlist?list=PLdo4fOcmZ0oX-DBuRG4u58ZTAJgBAeQ-t) - veřejně dostupné streamy z meetingů mezi vývojářema v Microsoftu ohledně toho, co se aktuálně děje a na čem se pracuje

## Podcasty
* [.NET Rocks](https://www.dotnetrocks.com/) - 2 hodně zkušení hostitelé - Richard Campbell a Carl Franklin, 1 host, různá témata (hlavně) z .NET světa
* [The .NET MAUI Podcast](https://www.dotnetmauipodcast.com/) - .NET MAUI, James Montemagno, David Ortinau a Matt Soucoup
* [The ReadME Podcast](https://github.com/readme/podcast) - podcast GitHubu

---

# Úpravy přednášek

Přednášky jsou psané v [Slidev](https://sli.dev). Jak je spustit a upravit, popisuje [Lectures/README.md](Lectures/README.md).
