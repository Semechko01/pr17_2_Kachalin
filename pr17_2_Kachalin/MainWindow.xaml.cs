using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;
namespace pr17_2_Kachalin
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            listbox2.ItemsSource = NmaesCountres;
            StreamReader sw = File.OpenText("CountreNames.txt");
            while(!sw.EndOfStream)
            {
                string st = sw.ReadLine();
                NmaesCountres.Add(st);
            }
        }
        List<string> NmaesCountres = new List<string>();
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (textbox1.Text.Length == 0)
                {
                    MessageBox.Show("Пустая строка для массива");
                    return;
                }
                string[] ints = textbox1.Text.Split(' ');
                List<float> massive = ints.Select(float.Parse).ToList();
                var massiveCount = massive.GroupBy(x => x).Select(g=> new {Value = g.Key, Count = g.Count() }).OrderBy(x => x.Value);
                foreach(var w in massiveCount)
                    listbox1.Items.Add($"{w.Value} встречается {w.Count} == {w.Value * w.Count}");
                string qwew = "";
                foreach (var w in massiveCount)
                {
                    qwew += $"{w.Value} ";
                }
                listbox1.Items.Add($"Новый список: {qwew}");
            }
            catch
            {
                textbox1.Text = "";
                MessageBox.Show("Так заполнять массив нельзя");
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            try
            {
                if (textbox2.Text.Length == 0 || textbox3.Text.Length == 0)
                {
                    MessageBox.Show("Пустая строка");
                    return;
                }
                int sw = Convert.ToInt32(textbox3.Text);
                if(sw < 1)
                {
                    MessageBox.Show("Слишком маленькое население");
                    return;
                }
                if(NmaesCountres.Where(s => s.Split('|')[0] == textbox2.Text).ToList().Count > 0)
                {
                    MessageBox.Show("Такое название страны уже есть");
                    return;
                }
                foreach(var sw2 in textbox2.Text)
                {
                    if (!Char.IsLetter(sw2) && sw != ' ')
                    {
                        MessageBox.Show("Не правильно заполненое название страны");
                        return;
                    }
                }
                NmaesCountres.Add($"{textbox2.Text}|{sw}");
                listbox2.ItemsSource = null;
                listbox2.ItemsSource = NmaesCountres;
                textbox2.Text = "";
                textbox3.Text = "";
            }
            catch
            {
                MessageBox.Show("Не тот тип данных");
            }
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            try
            {
                if(Convert.ToInt32(textboxcount.Text) < 0)
                {
                    MessageBox.Show("Нельзя писать такую численость");
                    return;
                }
                listbox3.Items.Clear();
                if (listbox5.Text.Length > 1)
                {
                    MessageBox.Show("Для поиска должна быть одна буква или пустая строка");
                    return;
                }
                List<string> CountreNames = new List<string>();
                if (listbox5.Text.Length == 1)
                    CountreNames = NmaesCountres.Where(S => Convert.ToInt32(S.Split('|')[1]) > Convert.ToInt32(textboxcount.Text) && S.Split('|')[0][0].ToString() == listbox5.Text).Select(s => s.Split('|')[0]).ToList().OrderByDescending(name => name.Length).ToList();
                else
                    CountreNames = NmaesCountres.Where(S => Convert.ToInt32(S.Split('|')[1]) > Convert.ToInt32(textboxcount.Text)).Select(s => s.Split('|')[0]).ToList().OrderByDescending(name => name.Length).ToList();
                foreach (string sw in CountreNames)
                {
                    foreach(string jk in NmaesCountres)
                    {
                        if(sw == jk.Split('|')[0])
                        {
                            listbox3.Items.Add($"{sw} | {jk.Split('|')[1]}");
                        }
                    }
                }

            }
            catch
            {
                MessageBox.Show("Не тот тип данных");
            }
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void textbox1_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}
