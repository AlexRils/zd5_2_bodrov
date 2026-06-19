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
    public partial class Sad5 : ContentPage
    {

        public Sad5(double maxValue)
        {
            InitializeComponent();

            ResultLabel.Text = maxValue.ToString();


        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            //

            await Navigation.PopModalAsync();


        }
    }
}