using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for AnimationWindow.xaml
    /// </summary>
    public partial class AnimationWindow : Window
    {
        public AnimationWindow()
        {
            
            InitializeComponent();
            comboBoxColor.ItemsSource = typeof(Colors).GetProperties();
        }

        private void Animation_Click(object sender, RoutedEventArgs e)
        {
            var selectedItemFill = (PropertyInfo)comboBoxColor.SelectedItem;
            if (selectedItemFill == null && size.Text == "" && duration.Text == "")
            {
                System.Windows.MessageBox.Show("Morate izabrati bar jednu opciju!");
                return;
            }

            if(int.TryParse(size.Text, out int numSize) && size.Text != "")
            {
                if (numSize < 0)
                {
                    System.Windows.MessageBox.Show("Velicina mora biti vece od 0!");
                    return;
                }
                else
                {
                    MainWindow.size = numSize;
                }
            }
            else
            {
                if (size.Text != "")
                {
                    System.Windows.MessageBox.Show("Velicina mora biti broj!");
                    return;
                }
            }

            if (int.TryParse(duration.Text, out int numDur) && duration.Text != "")
            {
                if (numDur < 1)
                {
                    System.Windows.MessageBox.Show("Trajanje mora biti vece od 1sec!");
                    return;
                }
                else
                {
                    MainWindow.duration = numDur;
                }
            }
            else
            {
                if (duration.Text != "")
                {
                    System.Windows.MessageBox.Show("Trajanje mora biti broj!");
                    return;
                }
            }

            if (selectedItemFill != null)
            {
                var color = (Color)selectedItemFill.GetValue(null, null);
                MainWindow.animationColor = color;
                MainWindow.animationCol = true;
            }

            this.Close();
            
        }
    }
}
