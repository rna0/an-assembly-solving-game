using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;

namespace lomda
{
    public partial class MainWindow : Window
    {
        const string PUSHo = "PUSH";
        const string PULLo = "PULL";
        const string LOOPo = "LOOP";
        const string ELOOPo = "ELOOP";
        const string INCo = "INC";
        const string DECo = "DEC";
        const string MOVABo = "MOV A B";
        const string MOVBAo = "MOV B A";
        const string MOVACo = "MOV A C";
        const string MOVCAo = "MOV C A";
        const string ADDo = "ADD";
        const string SUBo = "SUB";
        const string MULo = "MUL";
        const string DIVo = "DIV";
        const string FINISHo = "FINISH";

        string DirPath = AppDomain.CurrentDomain.BaseDirectory, question = "";

        Stack<int> S = new Stack<int>();
        int A = 0;
        int B = 0;
        int C = 0;
        int ip = 0;
        int question_num = 1;
        int question_num_max = 1;

        Stack<string> past = new Stack<string>();
        string present = "";
        Stack<string> future = new Stack<string>();

        ObservableCollection<string> instructions = new ObservableCollection<string>();

        private string? _deferredError;

        public MainWindow()
        {
            InitializeComponent();
            listBox1.ItemsSource = instructions;
            config_num_of_questions();
            uploadQuestion();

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

        void config_num_of_questions()
        {
            string path = DirPath + "questions.json";
            if (File.Exists(path))
            {
                string json = File.ReadAllText(path, Encoding.UTF8);
                using var doc = JsonDocument.Parse(json);
                question_num_max = doc.RootElement.GetProperty("questions").GetArrayLength();
            }
            else
            {
                _deferredError = "Could not find questions.json";
            }
        }

        private async void help_Click(object? sender, RoutedEventArgs e)
        {
            string message = "";
            string path = DirPath + "help.json";

            if (File.Exists(path))
            {
                string json = File.ReadAllText(path, Encoding.UTF8);
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;

                message = root.GetProperty("title").GetString() + "\n";
                foreach (var entry in root.GetProperty("instructions").EnumerateArray())
                {
                    message += entry.GetProperty("name").GetString() + " - "
                             + entry.GetProperty("description").GetString() + "\n";
                }
            }
            else
            {
                message = "Could not find help.json";
            }

            message += "\n-made by rna0 \u00a9 2019 - 2026";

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

        private void PUSH_Click(object? sender, RoutedEventArgs e)
        {
            instructions.Add(instructions.Count.ToString("D4") + " " + PUSHo);
        }

        private void PULL_Click(object? sender, RoutedEventArgs e)
        {
            instructions.Add(instructions.Count.ToString("D4") + " " + PULLo);
        }

        private void LOOP_Click(object? sender, RoutedEventArgs e)
        {
            instructions.Add(instructions.Count.ToString("D4") + " " + LOOPo);
        }

        private void ELOOP_Click(object? sender, RoutedEventArgs e)
        {
            instructions.Add(instructions.Count.ToString("D4") + " " + ELOOPo);
        }

        private void INC_Click(object? sender, RoutedEventArgs e)
        {
            instructions.Add(instructions.Count.ToString("D4") + " " + INCo);
        }

        private void DEC_Click(object? sender, RoutedEventArgs e)
        {
            instructions.Add(instructions.Count.ToString("D4") + " " + DECo);
        }

        private void MOVAB_Click(object? sender, RoutedEventArgs e)
        {
            instructions.Add(instructions.Count.ToString("D4") + " " + MOVABo);
        }

        private void MOVBA_Click(object? sender, RoutedEventArgs e)
        {
            instructions.Add(instructions.Count.ToString("D4") + " " + MOVBAo);
        }

        private void MOVAC_Click(object? sender, RoutedEventArgs e)
        {
            instructions.Add(instructions.Count.ToString("D4") + " " + MOVACo);
        }

        private void MOVCA_Click(object? sender, RoutedEventArgs e)
        {
            instructions.Add(instructions.Count.ToString("D4") + " " + MOVCAo);
        }

        private void ADD_Click(object? sender, RoutedEventArgs e)
        {
            instructions.Add(instructions.Count.ToString("D4") + " " + ADDo);
        }

        private void SUB_Click(object? sender, RoutedEventArgs e)
        {
            instructions.Add(instructions.Count.ToString("D4") + " " + SUBo);
        }

        private void MUL_Click(object? sender, RoutedEventArgs e)
        {
            instructions.Add(instructions.Count.ToString("D4") + " " + MULo);
        }

        private void DIV_Click(object? sender, RoutedEventArgs e)
        {
            instructions.Add(instructions.Count.ToString("D4") + " " + DIVo);
        }

        private void FINISH_Click(object? sender, RoutedEventArgs e)
        {
            instructions.Add(instructions.Count.ToString("D4") + " " + FINISHo);
        }

        private void DELETE_Click(object? sender, RoutedEventArgs e)
        {
            var selectedItems = listBox1.Selection.SelectedItems.Cast<string>().ToList();
            foreach (var item in selectedItems)
                instructions.Remove(item);
            for (int i = 0; i < instructions.Count; i++)
            {
                instructions[i] = i.ToString("D4") + instructions[i].Substring(4);
            }
        }

        private void LINEUP_Click(object? sender, RoutedEventArgs e)
        {
            MoveItem(-1);
        }

        private void LINEDOWN_Click(object? sender, RoutedEventArgs e)
        {
            MoveItem(1);
        }

        public void MoveItem(int direction)
        {
            if (listBox1.SelectedItem == null || listBox1.SelectedIndex < 0)
                return;

            int newIndex = listBox1.SelectedIndex + direction;

            if (newIndex < 0 || newIndex >= instructions.Count)
                return;

            int oldIndex = listBox1.SelectedIndex;
            string selected = instructions[oldIndex];
            instructions.RemoveAt(oldIndex);
            instructions.Insert(newIndex, selected);
            listBox1.SelectedIndex = newIndex;

            for (int i = 0; i < instructions.Count; i++)
            {
                instructions[i] = i.ToString("D4") + instructions[i].Substring(4);
            }
        }

        void uploadQuestion()
        {
            label1.Text = label1.Text!.Substring(0, label1.Text.Length - 2) + question_num.ToString("D2");
            while (S.Any())
                S.Pop();
            A = 0;
            B = 0;
            C = 0;
            ip = 0;

            string path = DirPath + "questions.json";
            if (File.Exists(path))
            {
                string json = File.ReadAllText(path, Encoding.UTF8);
                using var doc = JsonDocument.Parse(json);
                var q = doc.RootElement.GetProperty("questions")[question_num - 1];

                foreach (var val in q.GetProperty("stack").EnumerateArray())
                    S.Push(val.GetInt32());

                A = q.GetProperty("A").GetInt32();
                B = q.GetProperty("B").GetInt32();
                C = q.GetProperty("C").GetInt32();
                richTextBox1.Text = q.GetProperty("text").GetString();
                question = q.GetProperty("solution").GetString() ?? "";
            }
            else
            {
                _deferredError = "Could not find questions.json";
            }
        }

        async Task<bool> checkQuestion()
        {
            bool suc = true;
            try
            {
                for (int i = 0; i < question.Length; i += 5)
                {
                    switch (question.Substring(i, 2))
                    {
                        case "S=":
                            if (S.Count() > 0 &&
                                S.Pop() == int.Parse(question[i + 2].ToString() + question[i + 3].ToString()))
                                suc = suc & true;
                            else
                                suc = false;
                            break;
                        case "A=":
                            if (A == int.Parse(question[i + 2].ToString() + question[i + 3].ToString()))
                                suc = suc & true;
                            else
                                suc = false;
                            break;
                        case "B=":
                            if (B == int.Parse(question[i + 2].ToString() + question[i + 3].ToString()))
                                suc = suc & true;
                            else
                                suc = false;
                            break;
                        case "C=":
                            if (C == int.Parse(question[i + 2].ToString() + question[i + 3].ToString()))
                                suc = suc & true;
                            else
                                suc = false;
                            break;
                        default:
                            suc = false;
                            break;
                    }
                }
            }
            catch (IndexOutOfRangeException)
            {
                var box = MessageBoxManager.GetMessageBoxStandard("Error",
                    "probably you tried to pass a var without D2 format\n" +
                    "for example: do- A=00 instead of A=0 after W", ButtonEnum.Ok);
                await box.ShowWindowDialogAsync(this);
                suc = false;
            }

            return suc;
        }

        void compileQuestions()
        {
            bool FINISH = false;
            int loop = 0, len = instructions.Count;
            while (!FINISH)
            {
                if (ip >= len)
                {
                    uploadQuestion();
                    break;
                }

                switch (instructions[ip].ToString().Substring(5))
                {
                    case (PUSHo):
                        S.Push(B);
                        break;
                    case (PULLo):
                        if (S.Count() == 0)
                        {
                            uploadQuestion();
                            FINISH = true;
                        }
                        else
                            B = S.Pop();

                        break;
                    case (LOOPo):
                        loop = ip;
                        break;
                    case (ELOOPo):
                        if (C > 1)
                        {
                            ip = loop;
                            C--;
                        }

                        break;
                    case (INCo):
                        ++C;
                        break;
                    case (DECo):
                        --C;
                        break;
                    case (MOVABo):
                        A = B;
                        break;
                    case (MOVBAo):
                        B = A;
                        break;
                    case (MOVACo):
                        A = C;
                        break;
                    case (MOVCAo):
                        C = A;
                        break;
                    case (ADDo):
                        A += B;
                        break;
                    case (SUBo):
                        A -= B;
                        break;
                    case (MULo):
                        A *= B;
                        break;
                    case (DIVo):
                        if (B != 0)
                        {
                            A /= B;
                        }

                        break;
                    case (FINISHo):
                        FINISH = true;
                        break;
                    default:
                        break;
                }

                ip++;
            }
        }

        private async void check_please_Click(object? sender, RoutedEventArgs e)
        {
            uploadQuestion();
            compileQuestions();
            if (await checkQuestion())
            {
                var box = MessageBoxManager.GetMessageBoxStandard("Result", "sucsess", ButtonEnum.Ok);
                await box.ShowWindowDialogAsync(this);
            }
            else
            {
                var box = MessageBoxManager.GetMessageBoxStandard("Result", "fail", ButtonEnum.Ok);
                await box.ShowWindowDialogAsync(this);
            }
        }

        void take_current()
        {
            present = "";
            for (int i = 0; i < instructions.Count; i++)
            {
                present += instructions[i].ToString() + '\n';
            }
        }

        void return_current()
        {
            instructions.Clear();
            if (present != null)
            {
                string[] to_list = present.Split('\n');
                for (int i = 0; i < to_list.Length; i++)
                {
                    if (to_list[i] != "")
                        instructions.Add(to_list[i]);
                }
            }
        }

        private void prevbutton_Click(object? sender, RoutedEventArgs e)
        {
            if (question_num > 1)
            {
                --question_num;
                uploadQuestion();

                take_current();
                future.Push(present);
                if (past.Any())
                {
                    present = past.Pop();
                    return_current();
                }
                else
                {
                    instructions.Clear();
                }
            }
        }

        private void nextbutton_Click(object? sender, RoutedEventArgs e)
        {
            if (question_num_max > question_num)
            {
                ++question_num;
                uploadQuestion();

                take_current();
                past.Push(present);
                if (future.Any())
                {
                    present = future.Pop();
                    return_current();
                }
                else
                {
                    instructions.Clear();
                }
            }
        }
    }
}