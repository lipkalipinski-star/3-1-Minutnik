using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;

namespace Minutnik;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _timer;
    private readonly List<string> _history = new();
    private decimal _workMinutes = 25;
    private decimal _breakMinutes = 5;
    private int _remainingSeconds;
    private int _cycles;
    private bool _isWorkSession = true;

    public MainWindow()
    {
        InitializeComponent();
        _remainingSeconds = GetDurationSeconds(_workMinutes);
        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _timer.Tick += OnTimerTick;
        UpdateDisplay();
    }

    private void OnStartPauseClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (_timer.IsEnabled)
        {
            _timer.Stop();
        }
        else
        {
            _timer.Start();
        }

        UpdateDisplay();
    }

    private void OnResetClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        _timer.Stop();
        _isWorkSession = true;
        _remainingSeconds = GetDurationSeconds(_workMinutes);
        _cycles = 0;
        _history.Clear();
        HistoryList.ItemsSource = _history.ToArray();
        InputFeedback.Text = string.Empty;
        UpdateDisplay();
    }

    private void OnTimerTick(object? sender, EventArgs e)
    {
        if (_remainingSeconds > 1)
        {
            _remainingSeconds--;
            UpdateDisplay();
            return;
        }

        _remainingSeconds = 0;
        if (_isWorkSession)
        {
            _cycles++;
            _history.Add($"{DateTime.Now:HH:mm} — cykl {_cycles}");
            HistoryList.ItemsSource = _history.ToArray();
            EmptyHistoryLabel.IsVisible = false;
            _isWorkSession = false;
            _remainingSeconds = GetDurationSeconds(_breakMinutes);
        }
        else
        {
            _isWorkSession = true;
            _remainingSeconds = GetDurationSeconds(_workMinutes);
        }

        UpdateDisplay();
    }

    private void OnDurationLostFocus(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (sender is TextBox input)
        {
            ApplyDurationInput(input);
        }
    }

    private void OnDurationKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && sender is TextBox input)
        {
            ApplyDurationInput(input);
            e.Handled = true;
        }
    }

    private void ApplyDurationInput(TextBox input)
    {
        var isWorkInput = input == WorkDurationInput;
        var currentMinutes = isWorkInput ? _workMinutes : _breakMinutes;
        if (!decimal.TryParse(input.Text?.Trim(), NumberStyles.AllowDecimalPoint, CultureInfo.CurrentCulture, out var minutes)
            || minutes <= 0
            || minutes > 180)
        {
            input.Text = FormatMinutes(currentMinutes);
            InputFeedback.Text = "Wpisz czas od 0,1 do 180 minut, używając separatora dziesiętnego z ustawień systemu.";
            return;
        }

        if (isWorkInput)
        {
            _workMinutes = minutes;
            if (_isWorkSession && !_timer.IsEnabled)
            {
                _remainingSeconds = GetDurationSeconds(_workMinutes);
            }
        }
        else
        {
            _breakMinutes = minutes;
            if (!_isWorkSession && !_timer.IsEnabled)
            {
                _remainingSeconds = GetDurationSeconds(_breakMinutes);
            }
        }

        input.Text = FormatMinutes(minutes);
        InputFeedback.Text = string.Empty;
        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        TimeLabel.Text = $"{_remainingSeconds / 60:00}:{_remainingSeconds % 60:00}";
        SessionLabel.Text = _isWorkSession ? "PRACA" : "PRZERWA";
        CycleCountLabel.Text = _cycles.ToString(CultureInfo.CurrentCulture);
        StartPauseButton.Content = _timer.IsEnabled ? "Pauza" : "Rozpocznij";
        EmptyHistoryLabel.IsVisible = _history.Count == 0;
    }

    private static int GetDurationSeconds(decimal minutes)
    {
        return (int)decimal.Round(minutes * 60, MidpointRounding.AwayFromZero);
    }

    private static string FormatMinutes(decimal minutes)
    {
        return minutes.ToString("0.##", CultureInfo.CurrentCulture);
    }
}