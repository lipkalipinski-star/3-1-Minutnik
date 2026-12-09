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

Stan sprawdzenia: 2026-12-09. Narzędzie do pomiaru tekstu: Hugging Face Tokenizer Playground (Xenova), https://huggingface.co/spaces/Xenova/the-tokenizer-playground.

- Liczba tokenów wiadomości po polsku: brak liczby; pomiaru w Tokenizer Playground nie wykonano w tej sesji.
- Liczba tokenów tłumaczenia tej samej wiadomości na angielski: brak liczby; tłumaczenia i pomiaru nie wykonano w tej sesji.
- Okno kontekstu i maksymalna długość odpowiedzi: brak liczby; środowisko GitHub Copilot nie ujawnia tu wybranego modelu ani jego limitów. Limity należy uzupełnić z dokumentacji konkretnego modelu, gdy będzie znany.