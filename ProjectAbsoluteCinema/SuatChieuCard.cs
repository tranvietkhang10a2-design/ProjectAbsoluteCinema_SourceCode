using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace ProjectAbsoluteCinema
{
    public partial class SuatChieuCard : UserControl
    {

        public Action<int> OnSelectShowtime;

        public SuatChieuCard()
        {
            InitializeComponent();
        }
        public void SetMovieData(string movieName,string genre,string imagePath)
        {
            lblMovie.Text = movieName;
            lblGenre.Text = genre;

            if (!string.IsNullOrEmpty(imagePath)
                && File.Exists(imagePath))
            {
                pictureBoxPoster.Image =
                    Image.FromFile(imagePath);

                pictureBoxPoster.SizeMode =
                    PictureBoxSizeMode.StretchImage;
            }
        }

        public void AddShowtimeButton(int showtimeId, string roomName, TimeSpan startTime)
        {
            Button btn = new Button();
            btn.Width = 100;
            btn.Height = 40;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Color.FromArgb(60, 60, 60);
            btn.ForeColor = Color.White;
            btn.Font = new Font(
                "Segoe UI",
                10,
                FontStyle.Bold
            );
            btn.Cursor = Cursors.Hand;
            btn.Margin = new Padding(5);
            btn.Text = startTime.ToString(@"hh\:mm") + " - " + roomName;
            btn.Click += (s, e) =>
            {
                OnSelectShowtime?.Invoke(showtimeId);
            };
            flowLayoutPanelShowTimes.Controls.Add(btn);
        }

        private void SuatChieuCard_Load(object sender, EventArgs e)
        {

        }

    }
}
