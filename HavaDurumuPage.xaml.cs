using Newtonsoft.Json;

namespace odev3gorsel
{
    public partial class HavaDurumuPage : ContentPage
    {
        // Senin aldığın API Key buraya eklendi
        private const string ApiKey = "8d7c9730dc973af7578440d323f52bbc";

        public HavaDurumuPage()
        {
            InitializeComponent();
            LoadSavedCity();
        }

        private async void GetWeather_Clicked(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(CityEntry.Text))
                await FetchWeatherData(CityEntry.Text);
        }

        private async Task FetchWeatherData(string city)
        {
            try
            {
                using HttpClient client = new HttpClient();
                string url = $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={ApiKey}&units=metric&lang=tr";

                var response = await client.GetStringAsync(url);
                var data = JsonConvert.DeserializeObject<dynamic>(response);

                CityLabel.Text = data?.name;
                TempLabel.Text = $"{data?.main?.temp}°C";
                DescLabel.Text = data?.weather[0]?.description;

                // ÖDEV GEREKSİNİMİ: Şehri cihaz hafızasına kaydetme
                Preferences.Set("LastSearchCity", city);
            }
            catch (Exception)
            {
                await DisplayAlert("Hata", "Şehir bulunamadı veya API henüz aktifleşmedi (Yeni alınan keylerin aktifleşmesi birkaç saat sürebilir).", "Tamam");
            }
        }

        private void LoadSavedCity()
        {
            string lastCity = Preferences.Get("LastSearchCity", "Bartın");
            CityEntry.Text = lastCity;
            _ = FetchWeatherData(lastCity);
        }
    }
}