namespace SedentaryReminder.Todo;

internal sealed class TodoPrioritySelector : FlowLayoutPanel
{
    private readonly RadioButton[] _levels = new RadioButton[TodoEntry.MaxPriority];

    internal static readonly Color HighestBack = Color.FromArgb(252, 236, 231);
    internal static readonly Color HighestText = Color.FromArgb(150, 49, 33);

    internal int Priority
    {
        get => Array.FindIndex(_levels, level => level.Checked) + 1;
        set => _levels[value - 1].Checked = true;
    }

    internal TodoPrioritySelector(int priority = TodoEntry.DefaultPriority)
    {
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        Anchor = AnchorStyles.Left;
        WrapContents = false;
        Margin = Padding.Empty;
        AccessibleName = "待办优先级，1 最低，5 最高";

        for (var level = TodoEntry.MinPriority; level <= TodoEntry.MaxPriority; level++)
        {
            var button = new RadioButton
            {
                Text = level.ToString(), AccessibleName = $"优先级 {level}",
                Appearance = Appearance.Button, TextAlign = ContentAlignment.MiddleCenter,
                FlatStyle = FlatStyle.Flat, UseVisualStyleBackColor = false,
                Size = new Size(26, 29), Margin = new Padding(0, 0, level < TodoEntry.MaxPriority ? 3 : 0, 0),
            };
            button.CheckedChanged += (_, _) => ApplySelectionStyle(button);
            ApplySelectionStyle(button);
            _levels[level - 1] = button;
            Controls.Add(button);
        }
        Priority = priority;
    }

    private static void ApplySelectionStyle(RadioButton button)
    {
        var highest = button.Text == TodoEntry.MaxPriority.ToString();
        var selected = button.Checked;
        button.BackColor = selected ? highest ? HighestBack : UiLayout.Selected : UiLayout.Surface;
        button.ForeColor = selected ? highest ? HighestText : UiLayout.Accent : UiLayout.Text;
        button.FlatAppearance.CheckedBackColor = button.BackColor;
        button.FlatAppearance.BorderColor = selected ? button.ForeColor : UiLayout.Border;
    }

    internal static bool TryGetShortcut(Keys keyData, out int priority)
    {
        var key = keyData & Keys.KeyCode;
        priority = key >= Keys.NumPad1 && key <= Keys.NumPad5
            ? key - Keys.NumPad0
            : key - Keys.D0;
        return (keyData & Keys.Modifiers) == Keys.Alt && priority is >= TodoEntry.MinPriority and <= TodoEntry.MaxPriority;
    }
}
