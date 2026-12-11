using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.LogicalTree;
using Avalonia.Metadata;

namespace Huskui.Avalonia.Controls;

public class SwitchContainer : TemplatedControl
{
    public static readonly DirectProperty<SwitchContainer, SwitchCases> CasesProperty =
        AvaloniaProperty.RegisterDirect<SwitchContainer, SwitchCases>(
            nameof(Cases),
            o => o.Cases,
            (o, v) => o.Cases = v
        );

    public static readonly DirectProperty<SwitchContainer, SwitchCase?> CurrentCaseProperty =
        AvaloniaProperty.RegisterDirect<SwitchContainer, SwitchCase?>(
            nameof(CurrentCase),
            o => o.CurrentCase,
            (o, v) => o.CurrentCase = v
        );

    public static readonly DirectProperty<SwitchContainer, object?> ValueProperty =
        AvaloniaProperty.RegisterDirect<SwitchContainer, object?>(
            nameof(Value),
            o => o.Value,
            (o, v) => o.Value = v,
            defaultBindingMode: BindingMode.OneWay
        );

    public static readonly DirectProperty<SwitchContainer, Type?> TargetTypeProperty =
        AvaloniaProperty.RegisterDirect<SwitchContainer, Type?>(
            nameof(TargetType),
            o => o.TargetType,
            (o, v) => o.TargetType = v,
            defaultBindingMode: BindingMode.OneTime
        );

    public static readonly StyledProperty<object?> ContentProperty = AvaloniaProperty.Register<
        SwitchContainer,
        object?
    >(nameof(Content));

    public object? Content
    {
        get => GetValue(ContentProperty);
        set => SetValue(ContentProperty, value);
    }

    [Content]
    public SwitchCases Cases
    {
        get;
        set => SetAndRaise(CasesProperty, ref field, value);
    } = [];

    public SwitchCase? CurrentCase
    {
        get;
        set => SetAndRaise(CurrentCaseProperty, ref field, value);
    }

    public object? Value
    {
        get;
        set => SetAndRaise(ValueProperty, ref field, value);
    }

    public Type? TargetType
    {
        get;
        set => SetAndRaise(TargetTypeProperty, ref field, value);
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        EvaluateCases();
    }

    protected override void OnAttachedToLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        base.OnAttachedToLogicalTree(e);

        EvaluateCases();

        if (Content is ILogical child && !LogicalChildren.Contains(child))
        {
            LogicalChildren.Add(child);
        }
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == ValueProperty || change.Property == TargetTypeProperty)
        {
            EvaluateCases();
        }
        else if (change.Property == ContentProperty)
        {
            if (change.OldValue is ILogical oldChild)
            {
                LogicalChildren.Remove(oldChild);
            }

            // Defer LogicalChildren.Add until attached when outside a ControlTemplate: inside a
            // DataTemplate, ContentPresenter sets InheritanceParent before LogicalParent, so
            // adding eagerly triggers AttachedToLogicalTree while $parent ancestors are broken.
            // Inside a ControlTemplate (TemplatedParent != null), ApplyTemplatedParent relies on
            // LogicalChildren to propagate TemplatedParent to the active case.
            if (
                change.NewValue is ILogical newChild
                && (((ILogical)this).IsAttachedToLogicalTree || TemplatedParent != null)
            )
            {
                LogicalChildren.Add(newChild);
            }
        }
    }

    private void EvaluateCases()
    {
        if (CurrentCase?.Value != null && CurrentCase.Value.Equals(Value))
        {
            return;
        }

        var result = Cases.EvaluateCases(Value, TargetType);

        if (result != CurrentCase)
        {
            Content = result?.Content;
            CurrentCase = result;
        }
    }
}
