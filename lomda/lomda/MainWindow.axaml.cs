using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using lomda.Models;
using lomda.Repositories;
using lomda.Services;
using lomda.Vm;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;

namespace lomda
{
    public partial class MainWindow : Window
    {
        private readonly string _basePath = AppDomain.CurrentDomain.BaseDirectory;
        private readonly QuestionRepository _questionRepo = new();
        private readonly HelpRepository _helpRepo = new();
        private readonly InstructionListManager _instructionManager = new();
        private readonly AssemblyVm _vm = new();

        private int _questionNumber = 1;
        private string? _deferredError;

        private readonly Stack<List<string>> _past = new();
        private readonly Stack<List<string>> _future = new();

        public MainWindow()
        {
            InitializeComponent();
            listBox1.ItemsSource = _instructionManager.Instructions;

            string? loadError = _questionRepo.Load(_basePath);
            if (loadError != null)
                _deferredError = loadError;

            LoadCurrentQuestion();
            Opened += MainWindow_Opened;
        }

        private async void MainWindow_Opened(object? sender, EventArgs e)
        {
            if (_deferredError != null)
            {
                var box = MessageBoxManager.GetMessageBoxStandard("Error", _deferredError, ButtonEnum.Ok);
                await box.ShowWindowDialogAsync(this);
                _deferredError = null;
            }
        }

        private void LoadCurrentQuestion()
        {
            if (_questionRepo.Count == 0) return;

            label1.Text = "Question Number: " + _questionNumber.ToString("D2");
            Question q = _questionRepo.Get(_questionNumber);
            _vm.Reset(q);
            richTextBox1.Text = q.Text;
        }

        private void Instruction_Click(object? sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string tag &&
                OpcodeExtensions.TryParseDisplay(tag, out Opcode opcode))
            {
                _instructionManager.AddInstruction(opcode);
            }
        }

        private void Delete_Click(object? sender, RoutedEventArgs e)
        {
            var selectedItems = listBox1.Selection.SelectedItems.Cast<string>();
            _instructionManager.DeleteSelected(selectedItems);
        }

        private void LineUp_Click(object? sender, RoutedEventArgs e)
        {
            if (listBox1.SelectedIndex >= 0)
                listBox1.SelectedIndex = _instructionManager.MoveItem(listBox1.SelectedIndex, -1);
        }

        private void LineDown_Click(object? sender, RoutedEventArgs e)
        {
            if (listBox1.SelectedIndex >= 0)
                listBox1.SelectedIndex = _instructionManager.MoveItem(listBox1.SelectedIndex, 1);
        }

        private async void CheckPlease_Click(object? sender, RoutedEventArgs e)
        {
            if (_questionRepo.Count == 0) return;

            Question q = _questionRepo.Get(_questionNumber);
            _vm.Reset(q);

            var opcodes = _instructionManager.ToOpcodeList();
            VmResult result = _vm.Execute(opcodes);

            string title;
            string message;
            if (!result.Success)
            {
                title = "Oops!";
                message = result.ErrorMessage ?? "Something went wrong — but don't let that stop you!";
            }
            else
            {
                var (success, error) = _vm.CheckSolution(q.Solution, result);
                if (success)
                {
                    title = "VICTORY!";
                    message = "Absolutely brilliant — you crushed it!";
                    int userLines = opcodes.Count;
                    int diff = userLines - q.OptimalLines;
                    if (diff > 0)
                        message += $"\n\nBut you're capable of even more — try solving it in {diff} fewer lines! (optimal: {q.OptimalLines})";
                }
                else
                {
                    title = "Not Quite!";
                    message = error ?? "So close! The answer isn't right yet — keep pushing, you've got this!";
                }
            }

            var box = MessageBoxManager.GetMessageBoxStandard(title, message, ButtonEnum.Ok);
            await box.ShowWindowDialogAsync(this);
        }

        private async void ShowSolution_Click(object? sender, RoutedEventArgs e)
        {
            if (_questionRepo.Count == 0) return;

            Question q = _questionRepo.Get(_questionNumber);
            var lines = new List<string>();
            for (int i = 0; i < q.Steps.Count; i++)
                lines.Add($"{(i + 1).ToString("D4")} {q.Steps[i]}");
            string display = string.Join("\n", lines);
            var box = MessageBoxManager.GetMessageBoxStandard("Solution", display, ButtonEnum.Ok);
            await box.ShowWindowDialogAsync(this);
        }

        private async void Help_Click(object? sender, RoutedEventArgs e)
        {
            string message = _helpRepo.LoadHelpText(_basePath);

            var helpWindow = new Window
            {
                Title = "Help",
                Width = 500,
                Height = 400,
                FlowDirection = FlowDirection.RightToLeft,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Content = new ScrollViewer
                {
                    Content = new TextBlock
                    {
                        Text = message,
                        TextWrapping = TextWrapping.Wrap,
                        Margin = new Thickness(12)
                    }
                }
            };
            await helpWindow.ShowDialog(this);
        }

        private void PrevButton_Click(object? sender, RoutedEventArgs e)
        {
            if (_questionNumber <= 1) return;

            _future.Push(_instructionManager.TakeSnapshot());
            _questionNumber--;
            LoadCurrentQuestion();

            if (_past.Count > 0)
                _instructionManager.RestoreSnapshot(_past.Pop());
            else
                _instructionManager.Clear();
        }

        private void NextButton_Click(object? sender, RoutedEventArgs e)
        {
            if (_questionNumber >= _questionRepo.Count) return;

            _past.Push(_instructionManager.TakeSnapshot());
            _questionNumber++;
            LoadCurrentQuestion();

            if (_future.Count > 0)
                _instructionManager.RestoreSnapshot(_future.Pop());
            else
                _instructionManager.Clear();
        }
    }
}
