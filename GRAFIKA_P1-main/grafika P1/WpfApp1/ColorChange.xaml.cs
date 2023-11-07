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
using System.Windows.Shapes;
using System.Windows.Forms;
using System.Reflection;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for ColorChange.xaml
    /// </summary>
    public partial class ColorChange : Window
    {
        String imageLocationSwitch = "";
        String imageLocationSub = "";
        String imageLocationNode = "";
        public ColorChange()
        {
            InitializeComponent();
            comboBoxSwitch.ItemsSource = typeof(Colors).GetProperties();
            comboBoxSub.ItemsSource = typeof(Colors).GetProperties();
            comboBoxNode.ItemsSource = typeof(Colors).GetProperties();
        }

        private void browseButtonSwitchClick(object sender, RoutedEventArgs e)
        {
            try
            {
                OpenFileDialog dialog = new OpenFileDialog();
                dialog.Filter = "jpg files(*.jpg)|*.jpg| PNG files(*.png)|*.png| All Files(*.*)|*.*";

                if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    imageLocationSwitch = dialog.FileName;
                    //image.Source = new BitmapImage(new Uri(imageLocation));

                }

            }
            catch (Exception)
            {
                System.Windows.Forms.MessageBox.Show("An Error Occured", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void browseButtonSubClick(object sender, RoutedEventArgs e)
        {
            try
            {
                OpenFileDialog dialog = new OpenFileDialog();
                dialog.Filter = "jpg files(*.jpg)|*.jpg| PNG files(*.png)|*.png| All Files(*.*)|*.*";

                if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    imageLocationSub = dialog.FileName;
                    //image.Source = new BitmapImage(new Uri(imageLocation));

                }

            }
            catch (Exception)
            {
                System.Windows.Forms.MessageBox.Show("An Error Occured", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void browseButtonNodeClick(object sender, RoutedEventArgs e)
        {
            try
            {
                OpenFileDialog dialog = new OpenFileDialog();
                dialog.Filter = "jpg files(*.jpg)|*.jpg| PNG files(*.png)|*.png| All Files(*.*)|*.*";

                if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    imageLocationNode = dialog.FileName;
                    //image.Source = new BitmapImage(new Uri(imageLocation));

                }

            }
            catch (Exception)
            {
                System.Windows.Forms.MessageBox.Show("An Error Occured", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void applyClick(object sender, RoutedEventArgs e)
        {
            var selectedItemFillSwitch = (PropertyInfo)comboBoxSwitch.SelectedItem;
            var selectedItemFillSub = (PropertyInfo)comboBoxSub.SelectedItem;
            var selectedItemFillNode = (PropertyInfo)comboBoxNode.SelectedItem;

            if(selectedItemFillSwitch == null && selectedItemFillSub == null && selectedItemFillNode == null && imageLocationSwitch.Equals("") && imageLocationSub.Equals("") && imageLocationNode.Equals(""))
            {
                System.Windows.MessageBox.Show("Morate izabrati bar jednu opciju!");
                return;
            }

            MainWindow.toChangeColor = true;
            if(selectedItemFillSwitch != null)
            {

                var colorSwitch = (Color)selectedItemFillSwitch.GetValue(null, null);
                MainWindow.switchCol = colorSwitch;
                MainWindow.switchC = true;

            }else if (!imageLocationSwitch.Equals(""))
            {
                MainWindow.switchPic = imageLocationSwitch;
            }

            if (selectedItemFillSub != null)
            {
                var colorSubs = (Color)selectedItemFillSwitch.GetValue(null, null);
                MainWindow.subCol = colorSubs;
                MainWindow.subC = true;

            }
            else if (!imageLocationSub.Equals(""))
            {
                MainWindow.subPic = imageLocationSub;
            }

            if (selectedItemFillNode != null)
            {
                var colorNode = (Color)selectedItemFillNode.GetValue(null, null);
                MainWindow.nodeCol = colorNode;
                MainWindow.nodeC = true;
            }
            else if (!imageLocationNode.Equals(""))
            {
                MainWindow.nodePic = imageLocationNode;
            }

            this.Close();
        }
    }
}
