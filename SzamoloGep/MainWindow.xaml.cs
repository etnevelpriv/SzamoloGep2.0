using System.Windows;

namespace SzamoloGep
{
	/// <summary>
	/// Interaction logic for MainWindow.xaml
	/// </summary>
	public partial class MainWindow : Window
	{
		public MainWindow()
		{
			InitializeComponent();
		}

		private string btn_00_Click(object sender, RoutedEventArgs e)
		{
			lb_calc.Content += (btn_00.Content.ToString() + " ");
			return (string)lb_calc.Content;
		}

		private string btn_0_Click(object sender, RoutedEventArgs e)
		{
			lb_calc.Content += (btn_0.Content.ToString() + " ");
			return (string)lb_calc.Content;
		}

		private string btn_1_Click(object sender, RoutedEventArgs e)
		{
			lb_calc.Content += (btn_1.Content.ToString() + " ");
			return (string)lb_calc.Content;
		}

		private string btn_2_Click(object sender, RoutedEventArgs e)
		{
			lb_calc.Content += (btn_2.Content.ToString() + " ");
			return (string)lb_calc.Content;
		}

		private string btn_3_Click(object sender, RoutedEventArgs e)
		{
			lb_calc.Content += (btn_3.Content.ToString() + " ");
			return (string)lb_calc.Content;
		}

		private string btn_4_Click(object sender, RoutedEventArgs e)
		{
			lb_calc.Content += (btn_4.Content.ToString() + " ");
			return (string)lb_calc.Content;
		}

		private string btn_5_Click(object sender, RoutedEventArgs e)
		{
			lb_calc.Content += (btn_5.Content.ToString() + " ");
			return (string)lb_calc.Content;
		}

		private string btn_6_Click(object sender, RoutedEventArgs e)
		{
			lb_calc.Content += (btn_6.Content.ToString() + " ");
			return (string)lb_calc.Content;
		}

		private string btn_7_Click(object sender, RoutedEventArgs e)
		{
			lb_calc.Content += (btn_7.Content.ToString() + " ");
			return (string)lb_calc.Content;
		}

		private void btn_8_Click(object sender, RoutedEventArgs e)
		{

		}

		private void btn_9_Click(object sender, RoutedEventArgs e)
		{

		}

		private void btn_multiply_Click(object sender, RoutedEventArgs e)
		{

		}

		private void btn_division_Click(object sender, RoutedEventArgs e)
		{

		}

		private void btn_minus_Click(object sender, RoutedEventArgs e)
		{

		}

		private void btn_plus_Click(object sender, RoutedEventArgs e)
		{

		}

		private void btn_equal_Click(object sender, RoutedEventArgs e)
		{

		}
	}
}