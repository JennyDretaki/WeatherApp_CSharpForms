using System.Text.Json;
using System.Text.Json.Serialization;

namespace WeatherApp
{
    public partial class Form1 : Form
    {
        // -----------------------------------------------------
        // HTTP CLIENT
        // -----------------------------------------------------

        private static readonly HttpClient httpClient =
            new HttpClient();

        // -----------------------------------------------------
        // COLORS
        // -----------------------------------------------------

        private readonly Color BackgroundColor =
            ColorTranslator.FromHtml("#09090B");

        private readonly Color SurfaceColor =
            ColorTranslator.FromHtml("#18181B");

        private readonly Color CardColor =
            ColorTranslator.FromHtml("#242429");

        private readonly Color TextColor =
            ColorTranslator.FromHtml("#F5F5F5");

        private readonly Color SecondaryTextColor =
            ColorTranslator.FromHtml("#A1A1AA");

        private readonly Color AccentColor =
            ColorTranslator.FromHtml("#4DA3FF");

        // -----------------------------------------------------
        // CURRENT LOCATION
        // -----------------------------------------------------

        private double? currentLatitude;
        private double? currentLongitude;

        private string currentLocationName = "";

        // -----------------------------------------------------
        // ANIMATION
        // -----------------------------------------------------

        private string currentAnimation = "clear";

        private int animationStep = 0;

        private int animationDirection = 1;

        private int originalIconLeft;
        private int originalIconTop;

        // -----------------------------------------------------
        // CONSTRUCTOR
        // -----------------------------------------------------

        public Form1()
        {
            InitializeComponent();

            ApplyTheme();

            originalIconLeft = lblWeatherIcon.Left;
            originalIconTop = lblWeatherIcon.Top;

            // Default city
            txtSearch.Text = "Athens";

            // Auto refresh κάθε 5 λεπτά
            autoRefreshTimer.Interval =
                5 * 60 * 1000;

            animationTimer.Interval = 350;

            animationTimer.Start();
        }

        // =====================================================
        // FORM LOAD
        // =====================================================

        private async void Form1_Load(
            object sender,
            EventArgs e)
        {
            await SearchLocationAsync();
        }

        // =====================================================
        // THEME
        // =====================================================

        private void ApplyTheme()
        {
            BackColor = BackgroundColor;
            ForeColor = TextColor;

            pnlSearch.BackColor = SurfaceColor;

            pnlWeather.BackColor = SurfaceColor;

            pnlDetails.BackColor = BackgroundColor;

            lblTitle.ForeColor = AccentColor;

            lblLocation.ForeColor = TextColor;

            lblTemperature.ForeColor = TextColor;

            lblCondition.ForeColor = SecondaryTextColor;

            lblLastUpdate.ForeColor = SecondaryTextColor;

            lblStatus.ForeColor = SecondaryTextColor;

            // Search TextBox
            txtSearch.BackColor = CardColor;
            txtSearch.ForeColor = TextColor;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;

            // Search button
            btnSearch.BackColor = AccentColor;
            btnSearch.ForeColor = Color.Black;

            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.FlatAppearance.BorderSize = 0;

            // Refresh
            btnRefresh.BackColor = CardColor;
            btnRefresh.ForeColor = TextColor;

            btnRefresh.FlatStyle = FlatStyle.Flat;

            btnRefresh.FlatAppearance.BorderColor =
                ColorTranslator.FromHtml("#3F3F46");

            chkAutoRefresh.ForeColor = TextColor;

            // Cards
            pnlFeelsLike.BackColor = CardColor;
            pnlHumidity.BackColor = CardColor;
            pnlWind.BackColor = CardColor;
            pnlPrecipitation.BackColor = CardColor;

            lblFeelsLikeTitle.ForeColor =
                SecondaryTextColor;

            lblHumidityTitle.ForeColor =
                SecondaryTextColor;

            lblWindTitle.ForeColor =
                SecondaryTextColor;

            lblPrecipitationTitle.ForeColor =
                SecondaryTextColor;

            lblFeelsLike.ForeColor = TextColor;
            lblHumidity.ForeColor = TextColor;
            lblWind.ForeColor = TextColor;
            lblPrecipitation.ForeColor = TextColor;
        }

        // =====================================================
        // SEARCH BUTTON
        // =====================================================

        private async void btnSearch_Click(
            object sender,
            EventArgs e)
        {
            await SearchLocationAsync();
        }

        // =====================================================
        // ENTER ΣΤΟ SEARCH
        // =====================================================

        private async void txtSearch_KeyDown(
            object sender,
            KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                await SearchLocationAsync();
            }
        }

        // =====================================================
        // SEARCH LOCATION
        // =====================================================

        private async Task SearchLocationAsync()
        {
            string city =
                txtSearch.Text.Trim();

            if (string.IsNullOrWhiteSpace(city))
            {
                MessageBox.Show(
                    "Γράψε πρώτα μία τοποθεσία.",
                    "Weather App",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            try
            {
                SetLoadingState(true);

                lblStatus.Text =
                    "Αναζήτηση τοποθεσίας...";

                // Μετατρέπουμε:
                //
                // Athens
                //
                // σε:
                //
                // latitude + longitude

                string encodedCity =
                    Uri.EscapeDataString(city);

                string geocodingUrl =
                    $"https://geocoding-api.open-meteo.com/v1/search" +
                    $"?name={encodedCity}" +
                    $"&count=1" +
                    $"&language=el" +
                    $"&format=json";

                using HttpResponseMessage response =
                    await httpClient.GetAsync(
                        geocodingUrl);

                response.EnsureSuccessStatusCode();

                string json =
                    await response.Content
                        .ReadAsStringAsync();

                GeocodingResponse? locationData =
                    JsonSerializer.Deserialize
                        <GeocodingResponse>(
                            json
                        );

                if (locationData?.Results == null ||
                    locationData.Results.Count == 0)
                {
                    MessageBox.Show(
                        "Δεν βρέθηκε αυτή η τοποθεσία.",
                        "Δεν βρέθηκε",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    lblStatus.Text =
                        "Η τοποθεσία δεν βρέθηκε.";

                    return;
                }

                GeoResult location =
                    locationData.Results[0];

                currentLatitude =
                    location.Latitude;

                currentLongitude =
                    location.Longitude;

                currentLocationName =
                    BuildLocationName(location);

                // Τώρα που έχουμε coordinates,
                // ζητάμε τον καιρό.

                await LoadWeatherAsync();
            }
            catch (HttpRequestException)
            {
                ShowApiError(
                    "Δεν ήταν δυνατή η επικοινωνία με το Weather API."
                );
            }
            catch (JsonException)
            {
                ShowApiError(
                    "Παρουσιάστηκε πρόβλημα κατά την ανάγνωση των δεδομένων."
                );
            }
            catch (Exception ex)
            {
                ShowApiError(
                    "Παρουσιάστηκε ένα απρόσμενο σφάλμα.\n\n"
                    + ex.Message
                );
            }
            finally
            {
                SetLoadingState(false);
            }
        }

        // =====================================================
        // LOAD WEATHER
        // =====================================================

        private async Task LoadWeatherAsync()
        {
            if (currentLatitude == null ||
                currentLongitude == null)
            {
                return;
            }

            try
            {
                SetLoadingState(true);

                lblStatus.Text =
                    "Λήψη καιρού...";

                string url =
                    "https://api.open-meteo.com/v1/forecast" +
                    $"?latitude={currentLatitude.Value.ToString(
                        System.Globalization.CultureInfo.InvariantCulture)}" +
                    $"&longitude={currentLongitude.Value.ToString(
                        System.Globalization.CultureInfo.InvariantCulture)}" +
                    "&current=" +
                    "temperature_2m," +
                    "relative_humidity_2m," +
                    "apparent_temperature," +
                    "precipitation," +
                    "weather_code," +
                    "wind_speed_10m" +
                    "&timezone=auto";

                using HttpResponseMessage response =
                    await httpClient.GetAsync(url);

                response.EnsureSuccessStatusCode();

                string json =
                    await response.Content
                        .ReadAsStringAsync();

                WeatherResponse? weather =
                    JsonSerializer.Deserialize
                        <WeatherResponse>(
                            json
                        );

                if (weather?.Current == null)
                {
                    throw new Exception(
                        "Το API δεν επέστρεψε δεδομένα καιρού."
                    );
                }

                DisplayWeather(
                    weather.Current
                );

                lblStatus.Text =
                    "Τα δεδομένα ενημερώθηκαν.";
            }
            catch (HttpRequestException)
            {
                ShowApiError(
                    "Δεν ήταν δυνατή η σύνδεση με το Weather API."
                );
            }
            catch (JsonException)
            {
                ShowApiError(
                    "Τα δεδομένα που επέστρεψε το API δεν ήταν έγκυρα."
                );
            }
            catch (Exception ex)
            {
                ShowApiError(
                    ex.Message
                );
            }
            finally
            {
                SetLoadingState(false);
            }
        }

        // =====================================================
        // DISPLAY WEATHER
        // =====================================================

        private void DisplayWeather(
            CurrentWeather weather)
        {
            lblLocation.Text =
                currentLocationName;

            lblTemperature.Text =
                $"{weather.Temperature:F0}°C";

            lblFeelsLike.Text =
                $"{weather.ApparentTemperature:F1}°C";

            lblHumidity.Text =
                $"{weather.RelativeHumidity}%";

            lblWind.Text =
                $"{weather.WindSpeed:F1} km/h";

            lblPrecipitation.Text =
                $"{weather.Precipitation:F1} mm";

            WeatherVisual visual =
                GetWeatherVisual(
                    weather.WeatherCode
                );

            lblCondition.Text =
                visual.Description;

            lblWeatherIcon.Text =
                visual.Icon;

            lblWeatherIcon.ForeColor =
                visual.Color;

            currentAnimation =
                visual.Animation;

            animationStep = 0;

            lblWeatherIcon.Left =
                originalIconLeft;

            lblWeatherIcon.Top =
                originalIconTop;

            lblLastUpdate.Text =
                $"Τελευταία ενημέρωση: " +
                $"{DateTime.Now:HH:mm:ss}";
        }

        // =====================================================
        // WEATHER CODE
        // =====================================================

        private WeatherVisual GetWeatherVisual(
            int weatherCode)
        {
            // CLEAR
            if (weatherCode == 0)
            {
                return new WeatherVisual
                {
                    Icon = "☀",
                    Description = "Καθαρός ουρανός",
                    Animation = "sun",
                    Color =
                        ColorTranslator.FromHtml(
                            "#FFD166")
                };
            }

            // PARTLY CLOUDY
            if (weatherCode == 1 ||
                weatherCode == 2)
            {
                return new WeatherVisual
                {
                    Icon = "🌤",
                    Description =
                        "Λίγες νεφώσεις",
                    Animation = "cloud",
                    Color =
                        ColorTranslator.FromHtml(
                            "#D4D4D8")
                };
            }

            // CLOUDY
            if (weatherCode == 3)
            {
                return new WeatherVisual
                {
                    Icon = "☁",
                    Description =
                        "Συννεφιά",
                    Animation = "cloud",
                    Color =
                        ColorTranslator.FromHtml(
                            "#A1A1AA")
                };
            }

            // FOG
            if (weatherCode == 45 ||
                weatherCode == 48)
            {
                return new WeatherVisual
                {
                    Icon = "≋",
                    Description = "Ομίχλη",
                    Animation = "cloud",
                    Color =
                        ColorTranslator.FromHtml(
                            "#D4D4D8")
                };
            }

            // DRIZZLE
            if (weatherCode >= 51 &&
                weatherCode <= 57)
            {
                return new WeatherVisual
                {
                    Icon = "🌦",
                    Description = "Ψιχάλα",
                    Animation = "rain",
                    Color =
                        ColorTranslator.FromHtml(
                            "#60A5FA")
                };
            }

            // RAIN
            if (weatherCode >= 61 &&
                weatherCode <= 67)
            {
                return new WeatherVisual
                {
                    Icon = "🌧",
                    Description = "Βροχή",
                    Animation = "rain",
                    Color =
                        ColorTranslator.FromHtml(
                            "#4DA3FF")
                };
            }

            // SNOW
            if (weatherCode >= 71 &&
                weatherCode <= 77)
            {
                return new WeatherVisual
                {
                    Icon = "❄",
                    Description = "Χιόνι",
                    Animation = "snow",
                    Color =
                        ColorTranslator.FromHtml(
                            "#BAE6FD")
                };
            }

            // SHOWERS
            if (weatherCode >= 80 &&
                weatherCode <= 82)
            {
                return new WeatherVisual
                {
                    Icon = "🌧",
                    Description = "Μπόρες",
                    Animation = "rain",
                    Color =
                        ColorTranslator.FromHtml(
                            "#4DA3FF")
                };
            }

            // SNOW SHOWERS
            if (weatherCode == 85 ||
                weatherCode == 86)
            {
                return new WeatherVisual
                {
                    Icon = "🌨",
                    Description =
                        "Χιονόπτωση",
                    Animation = "snow",
                    Color =
                        ColorTranslator.FromHtml(
                            "#E0F2FE")
                };
            }

            // THUNDERSTORM
            if (weatherCode >= 95)
            {
                return new WeatherVisual
                {
                    Icon = "⚡",
                    Description =
                        "Καταιγίδα",
                    Animation = "thunder",
                    Color =
                        ColorTranslator.FromHtml(
                            "#FDE047")
                };
            }

            return new WeatherVisual
            {
                Icon = "☁",
                Description =
                    "Άγνωστες συνθήκες",
                Animation = "cloud",
                Color = TextColor
            };
        }

        // =====================================================
        // ANIMATION
        // =====================================================

        private void animationTimer_Tick(
            object sender,
            EventArgs e)
        {
            animationStep++;

            switch (currentAnimation)
            {
                case "sun":

                    // Το σύμβολο μεγαλώνει / μικραίνει
                    if (animationStep % 2 == 0)
                    {
                        lblWeatherIcon.Font =
                            new Font(
                                "Segoe UI Symbol",
                                65F,
                                FontStyle.Bold
                            );
                    }
                    else
                    {
                        lblWeatherIcon.Font =
                            new Font(
                                "Segoe UI Symbol",
                                60F,
                                FontStyle.Bold
                            );
                    }

                    break;

                case "cloud":

                    // Το σύννεφο κινείται δεξιά/αριστερά
                    lblWeatherIcon.Left +=
                        3 * animationDirection;

                    if (lblWeatherIcon.Left >
                            originalIconLeft + 12 ||
                        lblWeatherIcon.Left <
                            originalIconLeft - 12)
                    {
                        animationDirection *= -1;
                    }

                    break;

                case "rain":

                    // Κινείται πάνω κάτω
                    lblWeatherIcon.Top =
                        originalIconTop +
                        (animationStep % 2 == 0
                            ? 4
                            : 0);

                    break;

                case "snow":

                    lblWeatherIcon.Top =
                        originalIconTop +
                        (animationStep % 3);

                    break;

                case "thunder":

                    lblWeatherIcon.Visible =
                        animationStep % 2 == 0;

                    break;

                default:

                    lblWeatherIcon.Left =
                        originalIconLeft;

                    lblWeatherIcon.Top =
                        originalIconTop;

                    lblWeatherIcon.Visible = true;

                    break;
            }

            if (currentAnimation != "thunder")
            {
                lblWeatherIcon.Visible = true;
            }
        }

        // =====================================================
        // MANUAL REFRESH
        // =====================================================

        private async void btnRefresh_Click(
            object sender,
            EventArgs e)
        {
            if (currentLatitude == null ||
                currentLongitude == null)
            {
                await SearchLocationAsync();

                return;
            }

            await LoadWeatherAsync();
        }

        // =====================================================
        // AUTO REFRESH
        // =====================================================

        private void chkAutoRefresh_CheckedChanged(
            object sender,
            EventArgs e)
        {
            if (chkAutoRefresh.Checked)
            {
                autoRefreshTimer.Start();

                lblStatus.Text =
                    "Auto refresh ενεργό: κάθε 5 λεπτά.";
            }
            else
            {
                autoRefreshTimer.Stop();

                lblStatus.Text =
                    "Auto refresh απενεργοποιήθηκε.";
            }
        }

        private async void autoRefreshTimer_Tick(
            object sender,
            EventArgs e)
        {
            if (currentLatitude != null &&
                currentLongitude != null)
            {
                await LoadWeatherAsync();
            }
        }

        // =====================================================
        // LOADING STATE
        // =====================================================

        private void SetLoadingState(
            bool loading)
        {
            btnSearch.Enabled = !loading;
            btnRefresh.Enabled = !loading;

            txtSearch.Enabled = !loading;

            Cursor =
                loading
                ? Cursors.WaitCursor
                : Cursors.Default;
        }

        // =====================================================
        // API ERROR
        // =====================================================

        private void ShowApiError(
            string message)
        {
            lblStatus.Text =
                "Σφάλμα κατά την ενημέρωση.";

            MessageBox.Show(
                message +
                "\n\nΈλεγξε τη σύνδεσή σου και προσπάθησε ξανά.",
                "Weather API Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }

        // =====================================================
        // LOCATION NAME
        // =====================================================

        private string BuildLocationName(
            GeoResult location)
        {
            List<string> parts =
                new List<string>();

            parts.Add(location.Name);

            if (!string.IsNullOrWhiteSpace(
                    location.Admin1))
            {
                parts.Add(location.Admin1);
            }

            if (!string.IsNullOrWhiteSpace(
                    location.Country))
            {
                parts.Add(location.Country);
            }

            return string.Join(
                ", ",
                parts.Distinct()
            );
        }

        // =====================================================
        // JSON CLASSES
        // =====================================================

        private class GeocodingResponse
        {
            [JsonPropertyName("results")]
            public List<GeoResult>? Results
            {
                get;
                set;
            }
        }

        private class GeoResult
        {
            [JsonPropertyName("name")]
            public string Name
            {
                get;
                set;
            } = "";

            [JsonPropertyName("latitude")]
            public double Latitude
            {
                get;
                set;
            }

            [JsonPropertyName("longitude")]
            public double Longitude
            {
                get;
                set;
            }

            [JsonPropertyName("country")]
            public string? Country
            {
                get;
                set;
            }

            [JsonPropertyName("admin1")]
            public string? Admin1
            {
                get;
                set;
            }
        }

        private class WeatherResponse
        {
            [JsonPropertyName("current")]
            public CurrentWeather? Current
            {
                get;
                set;
            }
        }

        private class CurrentWeather
        {
            [JsonPropertyName("temperature_2m")]
            public double Temperature
            {
                get;
                set;
            }

            [JsonPropertyName(
                "relative_humidity_2m")]
            public int RelativeHumidity
            {
                get;
                set;
            }

            [JsonPropertyName(
                "apparent_temperature")]
            public double ApparentTemperature
            {
                get;
                set;
            }

            [JsonPropertyName("precipitation")]
            public double Precipitation
            {
                get;
                set;
            }

            [JsonPropertyName("weather_code")]
            public int WeatherCode
            {
                get;
                set;
            }

            [JsonPropertyName(
                "wind_speed_10m")]
            public double WindSpeed
            {
                get;
                set;
            }
        }

        private class WeatherVisual
        {
            public string Icon
            {
                get;
                set;
            } = "";

            public string Description
            {
                get;
                set;
            } = "";

            public string Animation
            {
                get;
                set;
            } = "";

            public Color Color
            {
                get;
                set;
            }
        }
    }
}