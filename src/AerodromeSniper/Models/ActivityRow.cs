// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
using System.Windows.Media;

namespace AerodromeSniper.Models;

public class ActivityRow
{
    public required string Kind { get; init; }
    public required string Text { get; init; }
    public required string TimeText { get; init; }
    public required SolidColorBrush KindBrush { get; init; }
}
