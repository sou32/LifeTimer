using System;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;

namespace LifeTimer.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    [ObservableProperty]
    private DateTimeOffset? _targetDate = DateTimeOffset.Now.AddDays(1);

    [ObservableProperty]
    private DateTimeOffset _minDate = DateTimeOffset.Now;

    [ObservableProperty]
    private string _timeDifference = string.Empty;

    [ObservableProperty]
    private bool _isAlwaysOnTop;

    public MainWindowViewModel()
    {
        CalculateDifference();
        
        var timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };
        timer.Tick += (s, e) => CalculateDifference();
        timer.Start();
    }

    partial void OnTargetDateChanged(DateTimeOffset? value) => CalculateDifference();

    private void CalculateDifference()
    {
        if (TargetDate.HasValue)
        {
            var now = DateTimeOffset.Now;
            if (TargetDate.Value < now.Date)
            {
                TimeDifference = "過去の日付は選択できません";
                return;
            }

            var targetTime = TargetDate.Value.Date;
            var diff = targetTime - now;
            
            var hours = Math.Floor(diff.TotalHours);
            var minutes = diff.Minutes;
            var seconds = diff.Seconds;

            TimeDifference = $"差の時間: {hours:N0}時間 {minutes}分 {seconds}秒";
        }
        else
        {
            TimeDifference = "日付を選択してください";
        }
    }
}