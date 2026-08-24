namespace WeatherApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components =
            null;

        protected override void Dispose(
            bool disposing)
        {
            if (disposing &&
                components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components =
                new System.ComponentModel.Container();

            lblTitle = new Label();

            pnlSearch = new Panel();

            txtSearch = new TextBox();
            btnSearch = new Button();

            pnlWeather = new Panel();

            lblWeatherIcon = new Label();
            lblLocation = new Label();
            lblTemperature = new Label();
            lblCondition = new Label();

            pnlDetails = new Panel();

            pnlFeelsLike = new Panel();
            lblFeelsLikeTitle = new Label();
            lblFeelsLike = new Label();

            pnlHumidity = new Panel();
            lblHumidityTitle = new Label();
            lblHumidity = new Label();

            pnlWind = new Panel();
            lblWindTitle = new Label();
            lblWind = new Label();

            pnlPrecipitation = new Panel();
            lblPrecipitationTitle = new Label();
            lblPrecipitation = new Label();

            btnRefresh = new Button();

            chkAutoRefresh = new CheckBox();

            lblLastUpdate = new Label();

            lblStatus = new Label();

            autoRefreshTimer =
                new System.Windows.Forms.Timer(
                    components
                );

            animationTimer =
                new System.Windows.Forms.Timer(
                    components
                );

            pnlSearch.SuspendLayout();
            pnlWeather.SuspendLayout();

            pnlDetails.SuspendLayout();

            pnlFeelsLike.SuspendLayout();
            pnlHumidity.SuspendLayout();
            pnlWind.SuspendLayout();
            pnlPrecipitation.SuspendLayout();

            SuspendLayout();

            // =================================================
            // TITLE
            // =================================================

            lblTitle.Font =
                new Font(
                    "Segoe UI",
                    28F,
                    FontStyle.Bold
                );

            lblTitle.Location =
                new Point(0, 20);

            lblTitle.Name =
                "lblTitle";

            lblTitle.Size =
                new Size(850, 60);

            lblTitle.Text =
                "WEATHER";

            lblTitle.TextAlign =
                ContentAlignment.MiddleCenter;

            // =================================================
            // SEARCH PANEL
            // =================================================

            pnlSearch.Location =
                new Point(75, 100);

            pnlSearch.Name =
                "pnlSearch";

            pnlSearch.Size =
                new Size(700, 80);

            // Search TextBox

            txtSearch.Font =
                new Font(
                    "Segoe UI",
                    12F
                );

            txtSearch.Location =
                new Point(20, 23);

            txtSearch.Name =
                "txtSearch";

            txtSearch.PlaceholderText =
                "Αναζήτησε πόλη...";

            txtSearch.Size =
                new Size(510, 34);

            txtSearch.KeyDown +=
                txtSearch_KeyDown;

            // Search button

            btnSearch.Cursor =
                Cursors.Hand;

            btnSearch.Font =
                new Font(
                    "Segoe UI",
                    11F,
                    FontStyle.Bold
                );

            btnSearch.Location =
                new Point(550, 20);

            btnSearch.Name =
                "btnSearch";

            btnSearch.Size =
                new Size(130, 40);

            btnSearch.Text =
                "Search";

            btnSearch.UseVisualStyleBackColor =
                false;

            btnSearch.Click +=
                btnSearch_Click;

            pnlSearch.Controls.Add(
                txtSearch
            );

            pnlSearch.Controls.Add(
                btnSearch
            );

            // =================================================
            // WEATHER PANEL
            // =================================================

            pnlWeather.Location =
                new Point(75, 200);

            pnlWeather.Name =
                "pnlWeather";

            pnlWeather.Size =
                new Size(700, 270);

            // Weather Icon

            lblWeatherIcon.Font =
                new Font(
                    "Segoe UI Symbol",
                    60F,
                    FontStyle.Bold
                );

            lblWeatherIcon.Location =
                new Point(45, 50);

            lblWeatherIcon.Name =
                "lblWeatherIcon";

            lblWeatherIcon.Size =
                new Size(180, 130);

            lblWeatherIcon.Text =
                "☀";

            lblWeatherIcon.TextAlign =
                ContentAlignment.MiddleCenter;

            // Location

            lblLocation.Font =
                new Font(
                    "Segoe UI",
                    18F,
                    FontStyle.Bold
                );

            lblLocation.Location =
                new Point(250, 35);

            lblLocation.Name =
                "lblLocation";

            lblLocation.Size =
                new Size(410, 45);

            lblLocation.Text =
                "Athens";

            // Temperature

            lblTemperature.Font =
                new Font(
                    "Segoe UI",
                    38F,
                    FontStyle.Bold
                );

            lblTemperature.Location =
                new Point(245, 80);

            lblTemperature.Name =
                "lblTemperature";

            lblTemperature.Size =
                new Size(300, 80);

            lblTemperature.Text =
                "--°C";

            // Condition

            lblCondition.Font =
                new Font(
                    "Segoe UI",
                    14F
                );

            lblCondition.Location =
                new Point(250, 170);

            lblCondition.Name =
                "lblCondition";

            lblCondition.Size =
                new Size(400, 40);

            lblCondition.Text =
                "Αναμονή δεδομένων...";

            pnlWeather.Controls.Add(
                lblWeatherIcon
            );

            pnlWeather.Controls.Add(
                lblLocation
            );

            pnlWeather.Controls.Add(
                lblTemperature
            );

            pnlWeather.Controls.Add(
                lblCondition
            );

            // =================================================
            // DETAILS
            // =================================================

            pnlDetails.Location =
                new Point(75, 490);

            pnlDetails.Name =
                "pnlDetails";

            pnlDetails.Size =
                new Size(700, 125);

            // -------------------------------------------------
            // FEELS LIKE
            // -------------------------------------------------

            pnlFeelsLike.Location =
                new Point(0, 0);

            pnlFeelsLike.Name =
                "pnlFeelsLike";

            pnlFeelsLike.Size =
                new Size(160, 105);

            lblFeelsLikeTitle.Location =
                new Point(10, 15);

            lblFeelsLikeTitle.Name =
                "lblFeelsLikeTitle";

            lblFeelsLikeTitle.Size =
                new Size(140, 25);

            lblFeelsLikeTitle.Text =
                "Feels like";

            lblFeelsLikeTitle.TextAlign =
                ContentAlignment.MiddleCenter;

            lblFeelsLike.Font =
                new Font(
                    "Segoe UI",
                    16F,
                    FontStyle.Bold
                );

            lblFeelsLike.Location =
                new Point(10, 48);

            lblFeelsLike.Name =
                "lblFeelsLike";

            lblFeelsLike.Size =
                new Size(140, 40);

            lblFeelsLike.Text =
                "--°C";

            lblFeelsLike.TextAlign =
                ContentAlignment.MiddleCenter;

            pnlFeelsLike.Controls.Add(
                lblFeelsLikeTitle
            );

            pnlFeelsLike.Controls.Add(
                lblFeelsLike
            );

            // -------------------------------------------------
            // HUMIDITY
            // -------------------------------------------------

            pnlHumidity.Location =
                new Point(180, 0);

            pnlHumidity.Name =
                "pnlHumidity";

            pnlHumidity.Size =
                new Size(160, 105);

            lblHumidityTitle.Location =
                new Point(10, 15);

            lblHumidityTitle.Name =
                "lblHumidityTitle";

            lblHumidityTitle.Size =
                new Size(140, 25);

            lblHumidityTitle.Text =
                "Humidity";

            lblHumidityTitle.TextAlign =
                ContentAlignment.MiddleCenter;

            lblHumidity.Font =
                new Font(
                    "Segoe UI",
                    16F,
                    FontStyle.Bold
                );

            lblHumidity.Location =
                new Point(10, 48);

            lblHumidity.Name =
                "lblHumidity";

            lblHumidity.Size =
                new Size(140, 40);

            lblHumidity.Text =
                "--%";

            lblHumidity.TextAlign =
                ContentAlignment.MiddleCenter;

            pnlHumidity.Controls.Add(
                lblHumidityTitle
            );

            pnlHumidity.Controls.Add(
                lblHumidity
            );

            // -------------------------------------------------
            // WIND
            // -------------------------------------------------

            pnlWind.Location =
                new Point(360, 0);

            pnlWind.Name =
                "pnlWind";

            pnlWind.Size =
                new Size(160, 105);

            lblWindTitle.Location =
                new Point(10, 15);

            lblWindTitle.Name =
                "lblWindTitle";

            lblWindTitle.Size =
                new Size(140, 25);

            lblWindTitle.Text =
                "Wind";

            lblWindTitle.TextAlign =
                ContentAlignment.MiddleCenter;

            lblWind.Font =
                new Font(
                    "Segoe UI",
                    14F,
                    FontStyle.Bold
                );

            lblWind.Location =
                new Point(5, 48);

            lblWind.Name =
                "lblWind";

            lblWind.Size =
                new Size(150, 40);

            lblWind.Text =
                "-- km/h";

            lblWind.TextAlign =
                ContentAlignment.MiddleCenter;

            pnlWind.Controls.Add(
                lblWindTitle
            );

            pnlWind.Controls.Add(
                lblWind
            );

            // -------------------------------------------------
            // PRECIPITATION
            // -------------------------------------------------

            pnlPrecipitation.Location =
                new Point(540, 0);

            pnlPrecipitation.Name =
                "pnlPrecipitation";

            pnlPrecipitation.Size =
                new Size(160, 105);

            lblPrecipitationTitle.Location =
                new Point(5, 15);

            lblPrecipitationTitle.Name =
                "lblPrecipitationTitle";

            lblPrecipitationTitle.Size =
                new Size(150, 25);

            lblPrecipitationTitle.Text =
                "Precipitation";

            lblPrecipitationTitle.TextAlign =
                ContentAlignment.MiddleCenter;

            lblPrecipitation.Font =
                new Font(
                    "Segoe UI",
                    15F,
                    FontStyle.Bold
                );

            lblPrecipitation.Location =
                new Point(5, 48);

            lblPrecipitation.Name =
                "lblPrecipitation";

            lblPrecipitation.Size =
                new Size(150, 40);

            lblPrecipitation.Text =
                "-- mm";

            lblPrecipitation.TextAlign =
                ContentAlignment.MiddleCenter;

            pnlPrecipitation.Controls.Add(
                lblPrecipitationTitle
            );

            pnlPrecipitation.Controls.Add(
                lblPrecipitation
            );

            pnlDetails.Controls.Add(
                pnlFeelsLike
            );

            pnlDetails.Controls.Add(
                pnlHumidity
            );

            pnlDetails.Controls.Add(
                pnlWind
            );

            pnlDetails.Controls.Add(
                pnlPrecipitation
            );

            // =================================================
            // REFRESH BUTTON
            // =================================================

            btnRefresh.Cursor =
                Cursors.Hand;

            btnRefresh.Font =
                new Font(
                    "Segoe UI",
                    10F,
                    FontStyle.Bold
                );

            btnRefresh.Location =
                new Point(75, 640);

            btnRefresh.Name =
                "btnRefresh";

            btnRefresh.Size =
                new Size(160, 45);

            btnRefresh.Text =
                "↻ Refresh";

            btnRefresh.UseVisualStyleBackColor =
                false;

            btnRefresh.Click +=
                btnRefresh_Click;

            // =================================================
            // AUTO REFRESH
            // =================================================

            chkAutoRefresh.AutoSize =
                true;

            chkAutoRefresh.Font =
                new Font(
                    "Segoe UI",
                    10F
                );

            chkAutoRefresh.Location =
                new Point(270, 650);

            chkAutoRefresh.Name =
                "chkAutoRefresh";

            chkAutoRefresh.Size =
                new Size(210, 27);

            chkAutoRefresh.Text =
                "Auto refresh (5 min)";

            chkAutoRefresh.CheckedChanged +=
                chkAutoRefresh_CheckedChanged;

            // =================================================
            // LAST UPDATE
            // =================================================

            lblLastUpdate.Location =
                new Point(75, 705);

            lblLastUpdate.Name =
                "lblLastUpdate";

            lblLastUpdate.Size =
                new Size(350, 25);

            lblLastUpdate.Text =
                "Τελευταία ενημέρωση: --";

            // =================================================
            // STATUS
            // =================================================

            lblStatus.Location =
                new Point(425, 705);

            lblStatus.Name =
                "lblStatus";

            lblStatus.Size =
                new Size(350, 25);

            lblStatus.Text =
                "Ready";

            lblStatus.TextAlign =
                ContentAlignment.MiddleRight;

            // =================================================
            // TIMERS
            // =================================================

            autoRefreshTimer.Tick +=
                autoRefreshTimer_Tick;

            animationTimer.Tick +=
                animationTimer_Tick;

            // =================================================
            // FORM
            // =================================================

            AutoScaleDimensions =
                new SizeF(8F, 20F);

            AutoScaleMode =
                AutoScaleMode.Font;

            ClientSize =
                new Size(850, 760);

            Controls.Add(
                lblTitle
            );

            Controls.Add(
                pnlSearch
            );

            Controls.Add(
                pnlWeather
            );

            Controls.Add(
                pnlDetails
            );

            Controls.Add(
                btnRefresh
            );

            Controls.Add(
                chkAutoRefresh
            );

            Controls.Add(
                lblLastUpdate
            );

            Controls.Add(
                lblStatus
            );

            FormBorderStyle =
                FormBorderStyle.FixedSingle;

            MaximizeBox = false;

            Name =
                "Form1";

            StartPosition =
                FormStartPosition.CenterScreen;

            Text =
                "Weather App";

            Load +=
                Form1_Load;

            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();

            pnlWeather.ResumeLayout(false);

            pnlDetails.ResumeLayout(false);

            pnlFeelsLike.ResumeLayout(false);
            pnlHumidity.ResumeLayout(false);
            pnlWind.ResumeLayout(false);
            pnlPrecipitation.ResumeLayout(false);

            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;

        private Panel pnlSearch;
        private TextBox txtSearch;
        private Button btnSearch;

        private Panel pnlWeather;

        private Label lblWeatherIcon;
        private Label lblLocation;
        private Label lblTemperature;
        private Label lblCondition;

        private Panel pnlDetails;

        private Panel pnlFeelsLike;
        private Label lblFeelsLikeTitle;
        private Label lblFeelsLike;

        private Panel pnlHumidity;
        private Label lblHumidityTitle;
        private Label lblHumidity;

        private Panel pnlWind;
        private Label lblWindTitle;
        private Label lblWind;

        private Panel pnlPrecipitation;
        private Label lblPrecipitationTitle;
        private Label lblPrecipitation;

        private Button btnRefresh;

        private CheckBox chkAutoRefresh;

        private Label lblLastUpdate;
        private Label lblStatus;

        private System.Windows.Forms.Timer autoRefreshTimer;
        private System.Windows.Forms.Timer animationTimer;
    }
}