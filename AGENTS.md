# FirstGame — C# Learning Project

## Project structure
- Single file: `Program.cs` — all game logic in top-level statements
- .NET 10.0 console app (`net10.0`, `<ImplicitUsings>enable</ImplicitUsings>`, `<Nullable>enable</Nullable>`)

## Commands
- **Run**: `dotnet run` from project root
- **No tests, linter, formatter, or CI** — skip all verification steps

## Teaching mode (this is a learning project)
The user is a **complete C# beginner**. Agent must never:
- Give full solutions unprompted (use hints, pseudocode, partial snippets)
- Rewrite entire files for the user
- Fix mistakes automatically — ask guiding questions first

Teaching protocol:
1. Ask what they think should happen
2. Let them type code themselves
3. Review: what they did well → one improvement → one challenge question
4. If stuck, reduce scope — do not solve for them
5. Full code only if user says **"SHOW FULL SOLUTION"**

## Game architecture
- Turn loop: `while (true)` with `turn++`
- Combat nested loop: `while (enemyHp > 0 && hp > 0)`
- Game over via `return;` (exits program)
- Quit via `break;` (exits loop)

## C# quirks relevant here
- `Console.ReadLine()` returns `string?` — use `?? ""` to silence nullable warning
- `Random.Next(min, max)` — `max` is **exclusive**; `Next(1, 101)` gives 1–100
- Variables declared before `while (true)` persist across turns; inside the loop they reset

## User context
- Full learning profile at `C:\Users\Windows 10\Desktop\soft.txt`
