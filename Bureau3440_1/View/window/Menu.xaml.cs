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

namespace Bureau3440_1.View.window
{
	/// <summary>
	/// Логика взаимодействия для Menu.xaml
	/// </summary>
	public partial class Menu : Window
	{
		public Menu()
		{
			InitializeComponent();
		}
		private void CloseeButton_Click(object sender, RoutedEventArgs e)
		{
			Application.Current.Shutdown();
		}
		private void AuthoButton_Click(object sender, RoutedEventArgs e)
		{
			Application.Current.Shutdown();
		}
		private void MenuButton1_Click(object sender, RoutedEventArgs e)
		{
			Menu Menu = new Menu();
			Menu.Owner = this; // связываем с родителем
			Menu.ShowDialog(); // или Show(), если нужно не блокирующее
		}
		private void MenuButton2_Click(object sender, RoutedEventArgs e)
		{
			Menu Menu = new Menu();
			Menu.Owner = this; // связываем с родителем
			Menu.ShowDialog(); // или Show(), если нужно не блокирующее
		}
		private void MenuButton3_Click(object sender, RoutedEventArgs e)
		{
			Menu Menu = new Menu();
			Menu.Owner = this; // связываем с родителем
			Menu.ShowDialog(); // или Show(), если нужно не блокирующее
		}
		private void MenuButton4_Click(object sender, RoutedEventArgs e)
		{
			Menu Menu = new Menu();
			Menu.Owner = this; // связываем с родителем
			Menu.ShowDialog(); // или Show(), если нужно не блокирующее
		}
		private void ShowOrdersButton_Click(object sender, RoutedEventArgs e)
		{
			ShowOrders ShowOrders = new ShowOrders();
			ShowOrders.Owner = this; // связываем с родителем
			ShowOrders.ShowDialog(); // или Show(), если нужно не блокирующее
		}
	}
}
