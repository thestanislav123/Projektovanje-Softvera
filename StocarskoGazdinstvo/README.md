# 🐝 Stočarsko Gazdinstvo — Uputstvo

## Pokretanje

1. Otvori `StocarskoGazdinstvo.sln` u Visual Studio
2. Pritisni **F5** ili dugme **▶ Start**
3. Baza se kreira automatski pri prvom pokretanju

---

## Korisnici

| Korisnik | Lozinka | Uloga |
|---|---|---|
| admin | Admin123! | Administrator |
| pcelar | Pcelar123! | Pčelar |
| tehnolog | Tehnolog123! | Tehnolog |
| prodavac | Prodavac123! | Prodavac |
| vozac | Vozac1234! | Vozač |

---

## Ko šta radi

**Pčelar** — dodaje košnice, evidentira berbu meda, šalje serije tehnologu na testiranje

**Tehnolog** — prima serije od pčelara, ocenjuje kvalitet (1-5 zvezde), odobrava ili odbija

**Prodavac** — pregleda proizvode u radnji, podnosi zahteve za dopunu zaliha

**Admin** — upravlja korisnicima, pregledava finansije, odobrava zahteve prodavca

**Vozač** — pregleda isporuke, potvrđuje dostave, prijavljuje kvarove na vozilima

---

## Tok rada

```
Pčelar bere med
    → Evidentiraj berbu
    → Pošalji tehnologu

Tehnolog testira
    → Odobri / Odbij

Prodavac traži dopunu
    → Podnesi zahtev

Admin odobrava
    → Kreira isporuku za vozača

Vozač dostavlja
    → Potvrdi dostavu
```

---

## Napomena

Ako se pojavi greška pri pokretanju, obriši `gazdinstvo.db` iz foldera `bin\Debug\net8.0-windows\` — baza će se automatski ponovo kreirati.
