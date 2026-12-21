# Biblioteca — Laboratorul 5

Eduard Mihaila · Medii de programare și dezvoltare

Aplicația folosește ASP.NET Core Razor Pages, EF Core și Identity. Ramura `Laborator5` pornește dintr-o bază Lab 4 reconstruită după fișele laboratoarelor 2–4. Baza include relațiile din catalog, căutarea și sortarea cărților, listele pe editură și listele pe categorie.

## Rulare

Necesită .NET SDK 10. Din directorul proiectului:

```text
dotnet restore
dotnet run --launch-profile http
```

Deschide adresa locală afișată în terminal. Aplicația aplică automat migrațiile de catalog și Identity într-un fișier SQLite și înscrie cărți demonstrative. Profilul `http` pornește aplicația în modul **Development**.

Contul este creat prin **Cont nou**. Folosește o adresă fictivă, o parolă validă și apoi deschide mesajul HTML nou din folderul local `DevMail`. Linkul din mesaj confirmă contul. După autentificare, poți completa numele membrului și poți crea, edita, consulta sau șterge un împrumut. Mesajele de confirmare sunt salvate local pentru laborator.

Modul de înregistrare locală este activ doar în **Development**. Directorul `DevMail` și baza locală sunt excluse din Git și din arhiva de predare.

## Migrații

Migrațiile sunt deja incluse. Pentru a le aplica explicit:

```text
dotnet tool restore
dotnet ef database update --context LibraryContext
dotnet ef database update --context LibraryIdentityContext
```

Cele două contexte folosesc același fișier SQLite și tabele separate de istoric. Poți configura conexiunea prin `ConnectionStrings__Library`.
