using System;
using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;

namespace minutnik;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _timer;
    private int _workDurationMinutes = 25;
    private int _breakDurationMinutes = 5;
    private int _remainingSeconds;
    private int _completedCycles = 0;
    private bool _isRunning = false;
    private bool _isWorking = true;
    private readonly List<string> _history = new();

    public MainWindow()
    {
        InitializeComponent();

        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };
        _timer.Tick += Timer_Tick;

        _remainingSeconds = _workDurationMinutes * 60;
        UpdateDisplay();
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        if (_remainingSeconds > 0)
        {
            _remainingSeconds--;
            UpdateDisplay();
            return;
        }

        // When current period finishes (00:00 has elapsed for 1 second)
        if (_isWorking)
        {
            // Work finished -> Break starts automatically
            SwitchToBreak();
        }
        else
        {
            // Break finished -> completed cycle increments and switch to work
            _completedCycles++;
            _history.Add($"{DateTime.Now:HH:mm} — cykl {_completedCycles}");
HistoryList.ItemsSource = _history.ToArray();
            SwitchToWork();
        }
    }

    private void SwitchToBreak()
    {
        _isWorking = false;
        _remainingSeconds = _breakDurationMinutes * 60;
        UpdateDisplay();
    }

    private void SwitchToWork()
    {
        _isWorking = true;
        _remainingSeconds = _workDurationMinutes * 60;
        UpdateDisplay();
    }

    private void StartPauseButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_isRunning)
        {
            _timer.Stop();
            _isRunning = false;
            StartPauseButton.Content = "Start";
        }
        else
        {
            _timer.Start();
            _isRunning = true;
            StartPauseButton.Content = "Pauza";
        }
    }

    private void ResetButton_Click(object? sender, RoutedEventArgs e)
    {
        _timer.Stop();
        _isRunning = false;
        _isWorking = true;
        _completedCycles = 0;
        _remainingSeconds = _workDurationMinutes * 60;
        StartPauseButton.Content = "Start";
        UpdateDisplay();
    }

    private void WorkDurationInput_ValueChanged(object? sender, NumericUpDownValueChangedEventArgs e)
    {
        if (WorkDurationInput?.Value == null)
        {
            return;
        }

        _workDurationMinutes = Math.Max(1, (int)WorkDurationInput.Value.Value);

        if (!_isRunning && _isWorking)
        {
            _remainingSeconds = _workDurationMinutes * 60;
            if (TimeTextBlock != null)
            {
                UpdateDisplay();
            }
        }
    }

    private void BreakDurationInput_ValueChanged(object? sender, NumericUpDownValueChangedEventArgs e)
    {
        if (BreakDurationInput?.Value == null)
        {
            return;
        }

        _breakDurationMinutes = Math.Max(1, (int)BreakDurationInput.Value.Value);

        if (!_isRunning && !_isWorking)
        {
            _remainingSeconds = _breakDurationMinutes * 60;
            if (TimeTextBlock != null)
            {
                UpdateDisplay();
            }
        }
    }

    private void UpdateDisplay()
    {
        int minutes = _remainingSeconds / 60;
        int seconds = _remainingSeconds % 60;

        TimeTextBlock.Text = $"{minutes:D2}:{seconds:D2}";
        CyclesTextBlock.Text = _completedCycles.ToString();
        UpdateStatusBadge();
    }

    private void UpdateStatusBadge()
    {
        if (_isWorking)
        {
            StatusTextBlock.Text = "Praca";
            StatusBadge.Background = new SolidColorBrush(Color.Parse("#2E7D32"));
        }
        else
        {
            StatusTextBlock.Text = "Przerwa";
            StatusBadge.Background = new SolidColorBrush(Color.Parse("#E65100"));
        }
    }
}
