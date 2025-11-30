using System;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace RPSSL;

internal enum Shape
{
    Rock,
    Lizard,
    Scissors,
    Paper,
    Spock
}

public partial class MainWindow : Window
{
    private const uint WinningScore = 5;
    private uint _humanScore, _agentScore;

    public MainWindow()
    {
        InitializeComponent();
        UpdateUserInterface();
    }

    private void UpdateUserInterface()
    {
        HumanScoreTextBlock.Text = _humanScore.ToString();
        AgentScoreTextBlock.Text = _agentScore.ToString();

        if (_humanScore >= WinningScore)
            WinnerAnnounceTextBlock.Text = "Human wins";
        else if (_agentScore >= WinningScore)
            WinnerAnnounceTextBlock.Text = "Agent wins";
        else
            WinnerAnnounceTextBlock.Text = "";
    }

    private void ShapeButton_OnClick(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button button)
            return;

        Shape humanShape = button.Name switch
        {
            "RockButton" => Shape.Rock,
            "ScissorsButton" => Shape.Scissors,
            "PaperButton" => Shape.Paper,
            "SpockButton" => Shape.Spock,
            "LizardButton" => Shape.Lizard,
            _ => 0
        };

        var agentShape = Random.Shared.GetItems(Enum.GetValues<Shape>(), 1)[0];

        // Game logic: result = agent - human
        switch (agentShape - humanShape)
        {
            case 0: // tie
                break;

            case -4 or -2 or 1 or 3: // human wins
                _humanScore++;
                break;

            default: // agent wins
                _agentScore++;
                break;
        }

        UpdateUserInterface();
    }
}