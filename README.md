# Biblioteca — Laboratorul 6

Eduard Mihaila · Medii de programare și dezvoltare

Ramura `Laborator6` continuă aplicația ASP.NET Core Razor Pages din `Laborator5`.

## Rulare

Necesită .NET SDK 10. Din acest director:

```text
dotnet restore
dotnet run --launch-profile http
```

Deschide adresa locală afișată în terminal. Aplicația aplică migrațiile EF Core și creează rolurile `User` și `Admin` dacă lipsesc. Catalogul de cărți poate fi consultat fără cont.

## Probă cu roluri

Creează două conturi fictive din **Cont nou**. Pentru fiecare, deschide mesajul HTML nou din folderul local `DevMail` și confirmă adresa. Înregistrarea atribuie automat rolul `User`.

Acordă rolul `Admin` unuia dintre conturile confirmate din terminal, folosind e-mailul pe care l-ai ales:

```text
dotnet run --launch-profile http -- grant-admin bibliotecar@example.test
```

Comanda locală rulează numai în **Development** și se închide după acordarea rolului. Dacă ai fost deja autentificat cu acel cont, deconectează-te și autentifică-te din nou pentru a încărca rolul în sesiune.

| Acces | Pagini |
| --- | --- |
| Vizitator | Lista de cărți și detaliile unei cărți |
| User autentificat | Fluxul de împrumuturi din Laboratorul 5 |
| Admin autentificat | Crearea, editarea și ștergerea cărților, plus secțiunile Membri, Edituri și Categorii |

La cărți, titlul este obligatoriu și trebuie să aibă 3–150 de caractere. Prețul trebuie să fie între 0,01 și 500, cu cel mult două zecimale. La membri, e-mailul de cont este afișat doar pentru citire. Telefonul acceptă, de exemplu, `0722-123-123`, `0722.123.123` și `0722 123 123`.

Baza SQLite și mesajele de test din `DevMail` rămân locale. Șirul de conectare poate fi configurat prin `ConnectionStrings__Library`. Rolurile se gestionează prin ASP.NET Core Identity.
