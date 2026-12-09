# Minutnik

Minutnik Pomodoro z sesją pracy i przerwą, licznikiem oraz historią ukończonych sesji pracy. Domyślne długości to 25 i 5 minut; można je zmieniać w oknie (od 0,1 do 180 minut). Po zakończeniu pracy przerwa rozpoczyna się automatycznie. Po przerwie rozpoczyna się kolejna sesja pracy.

## Uruchomienie

```powershell
dotnet run
```

## Próba separatora dziesiętnego

Próba parsera długości w środowisku `pl-PL`, 2026-12-09:

- `25,5` jest przyjmowane jako 25 minut i 30 sekund.
- `25.5` jest odrzucane, a pole wraca do poprzedniej poprawnej wartości.

Parser korzysta z separatora dziesiętnego bieżącej kultury systemu i nie traktuje drugiego znaku jako separatora tysięcy.

## Tokeny i limity modelu

Wiadomość do zmierzenia: „Zbuduj minutnik w tym projekcie Avalonia. Ma odmierzać 25 minut pracy, potem 5 minut przerwy, i liczyć skończone cykle. Obie długości mają być do zmiany w oknie. Jeden przycisk start/pauza, drugi reset. Czas widoczny jako mm:ss, licznik cykli widoczny obok. Po skończonej pracy przerwa ma ruszyć sama. Interfejs po polsku, nazwy w kodzie po angielsku, bez dodatkowych bibliotek. Cała logika wprost w pliku MainWindow.axaml.cs, bez osobnych klas pośredniczących.”

Pomiar wykonano 2026-12-09 w Hugging Face Tokenizer Playground (Xenova), https://huggingface.co/spaces/Xenova/the-tokenizer-playground. Wybrany tokenizer: `gpt-4 / gpt-3.5-turbo / text-embedding-ada-002`.

- Liczba tokenów wiadomości po polsku: 163.
- Liczba tokenów tłumaczenia na angielski: 114. Tłumaczenie: “Build a timer in this Avalonia project. It should count down 25 minutes of work, then 5 minutes of break, and count completed cycles. Both durations should be editable in the window. One button for start/pause, another for reset. Show the time as mm:ss, with the cycle count next to it. When a work session ends, the break should start automatically. The interface should be in Polish, variable and class names in code in English, with no additional libraries. Keep all logic directly in MainWindow.axaml.cs, without separate intermediary classes.”
- Okno kontekstu i maksymalna długość odpowiedzi: brak liczby; środowisko GitHub Copilot nie ujawnia tu wybranego modelu ani jego limitów. Limity należy uzupełnić z dokumentacji konkretnego modelu, gdy będzie znany.
