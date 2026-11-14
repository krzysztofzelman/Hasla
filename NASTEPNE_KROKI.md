# Hasla — notatki i następne kroki

## Co działa (stan na 2026-07-31)

- Menu: 1 - generuj hasło, 2 - wyjście
- Walidacja długości hasła (8-32) — `int.TryParse` + pętla `while`
- ✅ **Poprawka 4 (zrobiona 2026-07-31):** walidacja odpowiedzi t/n — program pyta aż do skutku, dopóki nie wpiszesz "t" lub "n"
- Generowanie hasła: litery + opcjonalnie cyfry i znaki specjalne

## Poprawki do zrobienia (w tej kolejności)

### 1. ✅ ZROBIONE 2026-11-14 — bezpieczny losowy generator `RandomNumberGenerator`

- **Problem:** `Random rng = new Random()` jest przewidywalne (seed oparty na czasie) — teoretycznie ktoś mógłby odtworzyć wygenerowane hasło. Do haseł używa się kryptograficznie bezpiecznego `RandomNumberGenerator` z `System.Security.Cryptography`.
- **Co zmienić (3 miejsca):**
  1. Na początku pliku dopisać: `using System.Security.Cryptography;`
  2. Usunąć linię: `Random rng = new Random();`
  3. Zamienić `rng.Next(pula.Length)` na `RandomNumberGenerator.GetInt32(pula.Length)`
- **Nowy koncept do nauki:** metoda statyczna — wołana na nazwie klasy (jak narzędzie z półki), bez tworzenia obiektu (`new`)
- **Zrobione 2026-11-14** (commit `a97bea3`): `using System.Security.Cryptography;` na górze, linia `Random random = new Random();` usunięta, `random.Next(pula.Length)` → `RandomNumberGenerator.GetInt32(charPool.Length)`; build zielony (`NU1903` ignorować)

### 2. Gwarancja cyfr i znaków specjalnych w haśle

- **Problem:** jeśli użytkownik zaznaczy "t" dla cyfr, hasło może wylosować się samo z liter — program nie gwarantuje, że będzie tam chociaż jedna cyfra
- **Pomysł:** po wygenerowaniu sprawdzić metodą `haslo.Contains(...)`, czy hasło ma wymagany znak; jeśli nie — generować ponownie
- **Nowy koncept do nauki:** pętla `do-while` (wykonaj → sprawdź → powtórz) oraz metoda `string.Contains()`

## Inne pomysły na przyszłość (nie priorytetowe)

- Ocena siły hasła (słabe / średnie / mocne) — `string.Contains()` + zliczanie punktów
- Generowanie wielu haseł naraz — zagnieżdżone pętle
- Zapis haseł do pliku `.txt` — `File.AppendAllText`
- `StringBuilder` zamiast `string +=` — prawda, że lepsze, ale przy 32 znakach bez znaczenia (przedwczesna optymalizacja)
- Emoji (❌ 🔑) nie wyświetlają się w konsoli Visual Studio — opcjonalnie zamienić na zwykłe znaki
