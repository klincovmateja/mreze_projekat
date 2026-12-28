# Instant messaging aplikacija

Projekat: aplikacija za dopisivanje preko više servera i kanala, slično Discord-u.

**Autori:** Mateja Klincov PR 8/2024, Tamara Erić PR 12/2024

## Projekti

- **Server**: konzolna aplikacija za upravljanje serverima, kanalima i porukama
- **Klijent**: WPF aplikacija za korisnika
- **Zajednicko**: klase koje koriste oba projekta (poruke, slanje i prijem, šifrovanje)

## Pokretanje

Potrebni su Visual Studio i .NET Framework 4.7.2.

1. Otvoriti `InstantMessaging/InstantMessaging.slnx` i uraditi Build.
2. Pokrenuti **Server**, uneti servere i kanale. Prazan unos završava unos.
3. Kada se ispiše "Server čeka prijave...", pokrenuti jedan ili više **Klijenata**.
4. Uneti nadimak i IP adresu servera, pa izabrati server i kanal.

Komande na serveru tokom rada:

- `dodaj,server,kanal`: dodaje novi kanal
- `prikazi,server,kanal`: prikazuje poruke iz kanala

## Komunikacija

- Prijava klijenta: UDP, port 15000
- Izbor servera i kanala, slanje poruka: TCP, port 15001
- Poruke se šifruju algoritmom Keyword Cipher, a ključ je kanal + nadimak

Skica projekta je u `docs/skica_projekta.png`.