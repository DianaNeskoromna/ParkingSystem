using System.Text.RegularExpressions;

namespace ParkingAppMaui.Utils;

public class NumericEntryBehavior : Behavior<Entry>
{
    protected override void OnAttachedTo(Entry bindable)
    {
        bindable.TextChanged += OnTextChanged;
        base.OnAttachedTo(bindable);
    }

    protected override void OnDetachingFrom(Entry bindable)
    {
        bindable.TextChanged -= OnTextChanged;
        base.OnDetachingFrom(bindable);
    }

    private void OnTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (sender is Entry entry)
        {
            var text = e.NewTextValue;
            if (!Regex.IsMatch(text, @"^\d*\,?\d*$"))
            {
                entry.Text = e.OldTextValue;
            }
        }
    }
}
