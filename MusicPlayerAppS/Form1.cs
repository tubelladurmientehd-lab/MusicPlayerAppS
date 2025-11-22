using System;
using System.Drawing;
using System.IO;
using System.Media;
using System.Windows.Forms;

namespace MusicPlayerApp
{
    public class Form1 : Form
    {
        private TextBox txtFile;
        private Button btnOpen, btnPlay, btnStop;
        private SoundPlayer? player;
        private Label lblStatus; // Pequeño extra: Texto de estado

        public Form1()
        {
            BuildUI();
        }

        private void BuildUI()
        {
            // 1. Configuración de la Ventana (Estilo Dark Player)
            Text = "Reproductor WAV";
            Size = new Size(450, 200);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(30, 30, 30); // Gris oscuro
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            // Fuente general
            Font uiFont = new Font("Segoe UI", 10);

            // 2. Display de la canción (TextBox estilizado)
            txtFile = new TextBox
            {
                Location = new Point(20, 30),
                Width = 300,
                Height = 30,
                ReadOnly = true,
                BackColor = Color.FromArgb(50, 50, 50), // Gris más claro
                ForeColor = Color.Cyan, // Texto neón
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Consolas", 10), // Fuente monoespaciada tipo digital
                Text = " Seleccione un archivo..."
            };

            // 3. Botón Abrir (Carpeta)
            btnOpen = new Button
            {
                Text = "📂", // Icono de carpeta
                Location = new Point(330, 29),
                Width = 80,
                Height = 27,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Gray,
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnOpen.FlatAppearance.BorderSize = 0;

            // 4. Botón Play (Grande y Verde)
            btnPlay = new Button
            {
                Text = "▶ PLAY",
                Location = new Point(20, 80),
                Width = 190,
                Height = 50,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.SeaGreen,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Enabled = false // Desactivado al inicio
            };
            btnPlay.FlatAppearance.BorderSize = 0;

            // 5. Botón Stop (Grande y Rojo)
            btnStop = new Button
            {
                Text = "■ STOP",
                Location = new Point(220, 80),
                Width = 190,
                Height = 50,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.IndianRed,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnStop.FlatAppearance.BorderSize = 0;

            // --- LÓGICA (Igual que antes, solo adaptada a los nuevos controles) ---

            btnOpen.Click += (s, e) =>
            {
                using var of = new OpenFileDialog { Filter = "Archivos WAV|*.wav", Title = "Cargar Música" };
                if (of.ShowDialog() == DialogResult.OK)
                {
                    txtFile.Text = Path.GetFileName(of.FileName); // Solo mostrar nombre para que se vea mejor
                    txtFile.Tag = of.FileName; // Guardar la ruta completa en el Tag invisible
                    btnPlay.Enabled = true;
                    btnPlay.BackColor = Color.MediumSeaGreen; // Indicar que está activo
                }
            };

            btnPlay.Click += (s, e) =>
            {
                // Usamos el Tag donde guardamos la ruta completa
                string path = txtFile.Tag as string;

                if (string.IsNullOrEmpty(path) || !File.Exists(path)) return;

                try
                {
                    player?.Stop();
                    player = new SoundPlayer(path);
                    player.Load(); // Carga en memoria
                    player.Play(); // Reproduce una vez

                    // Feedback visual
                    txtFile.ForeColor = Color.Lime;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            };

            btnStop.Click += (s, e) =>
            {
                player?.Stop();
                txtFile.ForeColor = Color.Cyan; // Volver al color normal
            };

            Controls.AddRange(new Control[] { txtFile, btnOpen, btnPlay, btnStop });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) player?.Dispose();
            base.Dispose(disposing);
        }
    }
}
