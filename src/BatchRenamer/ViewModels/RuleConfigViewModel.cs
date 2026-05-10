using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using BatchRenamer.Models;
using BatchRenamer.Models.Enums;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BatchRenamer.ViewModels;

public partial class RuleConfigViewModel : ObservableObject
{
    [ObservableProperty]
    private RuleType _selectedRuleType = RuleType.Replace;

    [ObservableProperty]
    private RenameRule? _selectedRule;

    public ObservableCollection<RenameRule> Rules { get; } = new();

    public IEnumerable<RuleType> RuleTypes => Enum.GetValues<RuleType>();

    [RelayCommand]
    private void AddRule()
    {
        RenameRule rule = SelectedRuleType switch
        {
            RuleType.Replace => new ReplaceRule(),
            RuleType.Add => new AddRule(),
            RuleType.Number => new NumberRule(),
            RuleType.Case => new CaseRule(),
            RuleType.Regex => new RegexRule(),
            _ => new ReplaceRule()
        };

        Rules.Add(rule);
        SelectedRule = rule;
    }

    [RelayCommand]
    private void RemoveRule(RenameRule? rule)
    {
        if (rule != null && Rules.Contains(rule))
        {
            Rules.Remove(rule);
            if (SelectedRule == rule)
                SelectedRule = Rules.LastOrDefault();
        }
    }
}
