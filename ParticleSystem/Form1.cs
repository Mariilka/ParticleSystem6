using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ParticleSystem
{
    public partial class Form1 : Form
    {
        private CircularEmitter emitter;

        public Form1()
        {
            InitializeComponent();

            // Создаем битмап под размер picDisplay для предотвращения мерцания при перерисовке
            picDisplay.Image = new Bitmap(picDisplay.Width, picDisplay.Height);

            // Инициализируем наш круговой эмиттер строго по центру экрана PictureBox
            emitter = new CircularEmitter
            {
                CenterX = picDisplay.Width / 2,
                CenterY = picDisplay.Height / 2,
                OrbitRadius = tbRadius.Value,
                OrbitSpeed = tbSpeed.Value,
                ParticlesPerTick = tbCount.Value,

                // Делаем красивый огненный спектр: от золотого к красному
                ColorFrom = Color.Gold,
                ColorTo = Color.FromArgb(0, Color.DarkRed)
            };
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            // 1. Обновляем состояние системы
            emitter.UpdateState();

            // 2. Рендерим кадр на картинке
            using (var g = Graphics.FromImage(picDisplay.Image))
            {
                g.Clear(Color.Black); // Очистка фона в черный цвет

                // Включаем сглаживание для красивого отображения кружков
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                emitter.Render(g);             // Рисуем шлейф частиц
                emitter.DrawEmitterNode(g);    // Рисуем саму точку-источник и орбиту
            }

            // 3. Запрашиваем перерисовку элемента на форме
            picDisplay.Invalidate();
        }

        // Обработка прокрутки ползунка радиуса
        private void tbRadius_Scroll(object sender, EventArgs e)
        {
            emitter.OrbitRadius = tbRadius.Value;
            lblRadius.Text = $"Радиус орбиты: {tbRadius.Value}";
        }

        // Обработка прокрутки ползунка скорости движения
        private void tbSpeed_Scroll(object sender, EventArgs e)
        {
            emitter.OrbitSpeed = tbSpeed.Value;
            lblSpeed.Text = $"Скорость движения: {tbSpeed.Value}";
        }

        // Обработка прокрутки ползунка количества частиц за тик
        private void tbCount_Scroll(object sender, EventArgs e)
        {
            emitter.ParticlesPerTick = tbCount.Value;
            lblCount.Text = $"Частиц за тик: {tbCount.Value}";
        }
    }
}