# 03 — Number Guessing Game

The computer picks a secret number from 1 to 100 and you try to guess it, with
"too high / too low" hints, until you get it right.

## What you learn here (new)
- **`while` loops** — repeat until a condition is met (`while (true)` + `break`)
- **`Random`** — generate a random secret number
- **`break` / `continue`** — leave the loop, or skip to the next round
- **`int.TryParse`** — read numbers **safely** (no crash if the user types letters)
- **Counting** — track how many attempts were made

## How it works
1. `random.Next(1, 101)` chooses the secret number.
2. The loop keeps asking for a guess.
3. Bad input → `continue` (ask again). Too low/high → a hint. Correct → `break`.
4. After winning, it prints the number and the attempt count.

## Run it
```bash
dotnet run
```
