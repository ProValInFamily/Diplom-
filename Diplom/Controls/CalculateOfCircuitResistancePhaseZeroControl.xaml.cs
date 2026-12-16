using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace Diplom.Controls
{
    /// <summary>
    /// Логика взаимодействия для CalculateOfCircuitResistancePhaseZeroControl.xaml
    /// </summary>
    public partial class CalculateOfCircuitResistancePhaseZeroControl : UserControl
    {
        public CalculateOfCircuitResistancePhaseZeroControl()
        {
            InitializeComponent();
        }
        //обавить выгрузку данных в excel

        # region Variables
        private List<double> currentTC = new List<double>();
        private List<double> itog = new List<double>();
        #endregion

        private void CalculationRezultCommand(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Input.Text == "")
                {
                    itog.Clear();
                }
                var numberStrings = Input.Text.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var numberString in numberStrings)
                {
                    if (double.TryParse(numberString, out double number))
                    {
                        currentTC.Add(number);
                    }

                }
                foreach (var number in numberStrings)
                {
                    double rez = (226 / Convert.ToDouble(number));
                    itog.Add(rez);
                }
                foreach (var i in itog)
                {
                    Output.Text += (Math.Round(i, 2) + ";  ").ToString();
                }
                
            }
            catch (Exception ex)
            {
                Output.Text = "Неверный формат ввода данных, попробуйте снова";
            }
        }

        private void ClearAllCommand(object sender, RoutedEventArgs e)
        {
            Input.Text = "";
            Output.Text = "";
            currentTC.Clear();
            itog.Clear();
        }
    }
}
