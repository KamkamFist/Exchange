namespace Exchange
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object? sender, EventArgs e)
        {
            if(Dolar.IsChecked)
            {
                float kasa = float.Parse(Pln.Text);
                float kurs = float.Parse(DolarKurs.Text);
                kasa /= kurs;
                Usd.Text = kasa.ToString("0.00") + "$";
            }
            if (Euro.IsChecked)
            {
                float kasa = float.Parse(Pln.Text);
                float kurs = float.Parse(EuroKurs.Text);
                kasa /= kurs;
                Usd.Text = kasa.ToString("0.00") + "ojro";
            }
            if (Funt.IsChecked)
            {
                float kasa = float.Parse(Pln.Text);
                float kurs = float.Parse(FuntKurs.Text);
                kasa /= kurs;
                Usd.Text = kasa.ToString("0.00") + "funty";
            }

        }
    }
}
