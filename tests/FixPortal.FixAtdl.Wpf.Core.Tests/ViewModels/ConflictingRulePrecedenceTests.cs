using AwesomeAssertions;
using FixPortal.FixAtdl.Model.Controls;
using FixPortal.FixAtdl.Model.Elements;
using FixPortal.FixAtdl.Model.Enumerations;
using FixPortal.FixAtdl.Wpf.Core.ViewModels;

namespace FixPortal.FixAtdl.Wpf.Core.Tests.ViewModels;

/// <summary>
/// Audit U1: the FIXatdl library leaves precedence between two simultaneously active rules that
/// set one attribute to different values to the adapter (fixportal-fixatdl docs/usage.md, State rules
/// row). The adapter's rule is document order: the last active rule wins. The shared corpus only
/// covers same-valued rules, so this pins the disagreeing case.
/// </summary>
public class ConflictingRulePrecedenceTests
{
    [Theory]
    [InlineData(true, false, false)]
    [InlineData(false, true, true)]
    public void SimultaneouslyActiveConflictingRules_LastRuleInDocumentOrderWins(
        bool firstEnabled,
        bool secondEnabled,
        bool expectedEnabled
    )
    {
        var strategy = TestControls.MinimalStrategyWithOneRequiredControl();
        var qty = strategy.Controls["Qty"];
        var toggle = new CheckBox_t("Toggle");
        strategy.StrategyLayout.StrategyPanel.Controls.Add(toggle);
        qty.StateRules.Add(RuleOnToggle(firstEnabled));
        qty.StateRules.Add(RuleOnToggle(secondEnabled));
        var model = new EditViewModel(strategy);

        model.Controls[1].Value = true;

        model.Controls[0].Enabled.Should().Be(expectedEnabled);
    }

    private static StateRule_t RuleOnToggle(bool enabled) =>
        new()
        {
            Enabled = enabled,
            Edit = new Edit_t<Control_t>
            {
                Field = "Toggle",
                Operator = Operator_t.Equal,
                Value = "true",
            },
        };
}
