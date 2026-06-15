using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace ParticleSystem
{
    public class Emitter
    {
        // Список активных частиц
        protected List<Particle> particles = new List<Particle>();

        // Настройки генерации частиц
        public int ParticlesPerTick = 1;
        public int SpeedMin = 2;
        public int SpeedMax = 5;
        public int RadiusMin = 2;
        public int RadiusMax = 6;
        public int LifeMin = 20;
        public int LifeMax = 60;

        public Color ColorFrom = Color.Cyan;
        public Color ColorTo = Color.FromArgb(0, Color.Blue);

        // Положение центра окружности
        public float CenterX;
        public float CenterY;

        // Координаты самого эмиттера (меняются по окружности)
        public float X;
        public float Y;

        public virtual void ResetParticle(Particle particle, float tangentDirection)
        {
            particle.Life = Particle.rand.Next(LifeMin, LifeMax);
            particle.X = this.X;
            particle.Y = this.Y;

            // Направление жестко берется из касательной (в радианах)
            double directionInRadians = tangentDirection / 180 * Math.PI;
            float speed = Particle.rand.Next(SpeedMin, SpeedMax);

            particle.SpeedX = (float)(Math.Cos(directionInRadians) * speed);
            particle.SpeedY = (float)(Math.Sin(directionInRadians) * speed);

            particle.Radius = Particle.rand.Next(RadiusMin, RadiusMax);
        }

        public virtual Particle CreateParticle()
        {
            var particle = new ParticleColorful();
            particle.FromColor = ColorFrom;
            particle.ToColor = ColorTo;
            return particle;
        }

        public virtual void UpdateState(float tangentDirection)
        {
            int particlesToCreate = ParticlesPerTick;

            foreach (var particle in particles)
            {
                if (particle.Life <= 0)
                {
                    if (particlesToCreate > 0)
                    {
                        particlesToCreate--;
                        ResetParticle(particle, tangentDirection);
                    }
                }
                else
                {
                    particle.X += particle.SpeedX;
                    particle.Y += particle.SpeedY;
                    particle.Life -= 1;
                }
            }

            while (particlesToCreate >= 1)
            {
                particlesToCreate--;
                var particle = CreateParticle();
                ResetParticle(particle, tangentDirection);
                particles.Add(particle);
            }
        }

        public void Render(Graphics g)
        {
            foreach (var particle in particles)
            {
                particle.Draw(g);
            }
        }
    }

    // Класс эмиттера, вращающегося по окружности
    public class CircularEmitter : Emitter
    {
        public float OrbitRadius = 100; // Радиус орбиты (управляется трекбаром)
        public float OrbitSpeed = 2;    // Скорость вращения (управляется трекбаром)
        private float currentAngle = 0; // Текущий угол эмиттера на окружности

        public override void UpdateState(float dummy = 0)
        {
            // 1. Сдвигаем угол вращения эмиттера
            currentAngle += OrbitSpeed;
            if (currentAngle >= 360) currentAngle -= 360;

            // 2. Вычисляем текущие координаты эмиттера на окружности
            double angleRadians = currentAngle * Math.PI / 180;
            this.X = CenterX + (float)(OrbitRadius * Math.Cos(angleRadians));
            this.Y = CenterY + (float)(OrbitRadius * Math.Sin(angleRadians));

            // 3. Вычисляем угол касательной (перпендикуляр к радиусу: +90 градусов)
            float tangentDirection = currentAngle + 90;

            // 4. Вызываем базовое обновление состояния частиц
            base.UpdateState(tangentDirection);
        }

        // Метод отрисовки самого эмиттера (маленькая желтая точка-источник)
        public void DrawEmitterNode(Graphics g)
        {
            using (var b = new SolidBrush(Color.Yellow))
            {
                g.FillEllipse(b, X - 4, Y - 4, 8, 8);
            }
            // Пунктиром покажем орбиту
            using (var p = new Pen(Color.FromArgb(50, Color.White), 1))
            {
                p.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                g.DrawEllipse(p, CenterX - OrbitRadius, CenterY - OrbitRadius, OrbitRadius * 2, OrbitRadius * 2);
            }
        }
    }
}