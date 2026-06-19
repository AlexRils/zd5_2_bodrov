using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace zd4_bodrov
{
    public partial class MainPage : TabbedPage
    {

        string name;



        public MainPage(string name)
        {
            InitializeComponent();

            this.name = name;

            namepolsovatel.Text = name;

        }

        private void Slider_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            LabelSlider.Text = $"{Math.Round(e.NewValue)} %";
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            //кнопка рассчитать

            double sumcredit;

            int months;

            double obsum;

            double overobsum;

            if (double.TryParse(sum.Text, out sumcredit))
            {


                 if (int.TryParse(srok.Text, out months))
                 {



                    if (sumcredit < 30000000)
                    {


                        if (months < 360)
                        {



                            if (PIKER.SelectedIndex == -1)
                            {
                                DisplayAlert("ошибка", "Введите тип ", "ок");

                                return;
                            }


                            string vibor = PIKER.SelectedItem.ToString();

                                double polsun = Slider.Value;

                                double montchstavka = polsun / 100 / 12;

                                double montchplatesh;

                            if (vibor == "Аннуитетный")
                            {



                                if (montchstavka == 0)
                                {

                                    montchplatesh = sumcredit / months;

                                }
                                else
                                {

                                    montchplatesh = sumcredit * (Math.Pow(1 + montchstavka, months)) / (Math.Pow(1 + montchstavka, months) - 1);


                                }

                                obsum = montchplatesh * months;

                                overobsum = obsum - sumcredit;

                                label111.Text = "Ежемесячный платеж:" + montchplatesh.ToString("F2");

                                label222.Text = "Общая сумма" + obsum.ToString("F2");

                                label333.Text = "Переплата" + overobsum.ToString("F2");



                            }
                            else
                            {

                                    double principal = sumcredit / months;
                                    double totalInterest = 0;

                                    for (int i = 0; i < months; i++)
                                    {
                                        double remaining = sumcredit -  principal* i;
                                        totalInterest += remaining * montchstavka;
                                    }
                                    obsum = sumcredit + totalInterest;
                                    overobsum = totalInterest;

                                    montchplatesh = obsum / months;


                                obsum = montchplatesh * months;

                                overobsum = obsum - sumcredit;

                               

                                label222.Text = "Общая сумма" + obsum.ToString("F2");

                                label333.Text = "Переплата" + overobsum.ToString("F2");

                            }




                        }
                        else
                        {
                            DisplayAlert("ошибка", "Слишком долий срок", "ок");
                        }

                    }
                    else
                    {
                        DisplayAlert("Ошибка", "Не много тебе?", "OK");
                    }



                 }
                 else
                 {
                    DisplayAlert("Ошибка", "Введите срок кредита", "OK");
                 }
 
            }
            else
            {
                DisplayAlert("Ошибка", "Введите сумму кредита", "OK");
            }

           

        }

        private void Button_Clicked_1(object sender, EventArgs e)
        {

        }

        private async void Button_Clicked_2(object sender, EventArgs e)
        {
            //кнопка static

            double maxValue = Slider.Maximum;

            await Navigation.PushModalAsync(new Sad5(maxValue));



        }
    }
}
