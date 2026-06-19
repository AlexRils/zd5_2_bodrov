using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace zd4_bodrov
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class Welcome : ContentPage
    {
        public Welcome()
        {
            InitializeComponent();
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            //вход

            try
            {
                string text1 = username.Text;

                string text2 = password.Text;

                if (!string.IsNullOrWhiteSpace(text1) && !string.IsNullOrWhiteSpace(text2))
                {

                    await Navigation.PushAsync(new MainPage(text1));

                }
                else
                {
                    DisplayAlert("ошибка", "заполните поля", "ок");
                }


            }
            catch
            {
                DisplayAlert("ошибка", "неверные данные", "ок");
            }




        }
    }
}