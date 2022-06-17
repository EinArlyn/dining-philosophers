using DiningPhilosophers.Models;
using System;
using System.Threading;
using System.Windows.Forms;

namespace DiningPhilosophers
{
    public partial class Form1 : Form
    {
        #region Fields
        private Philosopher[] philosophers; // Массив с моделями философов
        private int foodUnits; // Количество едениц еды
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор для инициализации компонентов
        /// </summary>
        public Form1() => InitializeComponent();
        #endregion

        #region Events
        private void Form1_Load(object sender, EventArgs e)
        {
            philosophers = new Philosopher[5];
            foodUnits = 100;
            labelFoodUnits.Text = $"Едениц еды: {foodUnits}";
            for (int i = 0; i < philosophers.Length; i++)
            {
                philosophers[i] = new Philosopher()
                {
                    Thread = new Thread(FlowAction) { Name = $"{i + 1}" },
                    LeftHand = i == 0 ? new Mutex() : philosophers[i - 1].RightHand,
                    RightHand = i == philosophers.Length - 1 ? philosophers[0].LeftHand : new Mutex()
                };
                philosophers[i].Thread.Start();
            }
        }
        #endregion

        #region Methods
        /// <summary>
        /// Метод реализовывающий процесс размышления, взаимодействия с вилками и поедания еды
        /// </summary>
        private void FlowAction()
        {
            int i = Convert.ToInt32(Thread.CurrentThread.Name);

            while (foodUnits > 0)
            {
                Random rnd = new Random();
                int sleep = rnd.Next(500, 3000);
                SetStatus(i, "Размышляет");
                SetLog($"Философ {i}, размышляет {sleep} мс.");
                Thread.Sleep(sleep);

                philosophers[i - 1].LeftHand.WaitOne();
                SetFork(i, true, true);
                philosophers[i - 1].RightHand.WaitOne();
                SetFork(i, true, false);

                if (foodUnits <= 0)
                {
                    philosophers[i - 1].RightHand.ReleaseMutex();
                    SetFork(i, false, false);
                    philosophers[i - 1].LeftHand.ReleaseMutex();
                    SetFork(i, false, true);
                    break;
                }

                Eat(i, 1);

                philosophers[i - 1].LeftHand.ReleaseMutex();
                SetFork(i, false, true);
                philosophers[i - 1].RightHand.ReleaseMutex();
                SetFork(i, false, false);
            }
            SetStatus(i, "Еды нет...");
            SetLog($"Философ {i}, Еда закончилась");
        }

        /// <summary>
        /// Метод для добавления логов о работе приложения
        /// </summary>
        /// <param name="value">Строка лога</param>
        private void SetLog(string value) => logText.BeginInvoke((MethodInvoker)delegate { logText.AppendText($"[{DateTime.Now}] {value}\n"); });

        /// <summary>
        /// Метод для визуализации статуса философа
        /// </summary>
        /// <param name="value">Номер философа</param>
        /// <param name="status">Статус философа</param>
        private void SetStatus(int value, string status)
        {
            switch (value)
            {
                case 1:
                    {
                        P1.BeginInvoke((MethodInvoker)delegate { P1.Text = status; });
                        break;
                    }
                case 2:
                    {
                        P2.BeginInvoke((MethodInvoker)delegate { P2.Text = status; });
                        break;
                    }
                case 3:
                    {
                        P3.BeginInvoke((MethodInvoker)delegate { P3.Text = status; });
                        break;
                    }
                case 4:
                    {
                        P4.BeginInvoke((MethodInvoker)delegate { P4.Text = status; });
                        break;
                    }
                case 5:
                    {
                        P5.BeginInvoke((MethodInvoker)delegate { P5.Text = status; });
                        break;
                    }
            }
        }

        /// <summary>
        /// Метод для визуализации вилки
        /// </summary>
        /// <param name="value">Номер философа</param>
        /// <param name="isTake">Берёт ли философ вилку</param>
        /// <param name="isLeft">Левая ли это вилка</param>
        private void SetFork(int value, bool isTake, bool isLeft)
        {
            switch (value)
            {
                case 1:
                    {
                        if (isLeft)
                            PL1.BeginInvoke((MethodInvoker)delegate { PL1.Checked = isTake; });
                        else
                            PP1.BeginInvoke((MethodInvoker)delegate { PP1.Checked = isTake; });
                        break;
                    }
                case 2:
                    {
                        if (isLeft)
                            PL2.BeginInvoke((MethodInvoker)delegate { PL2.Checked = isTake; });
                        else
                            PP2.BeginInvoke((MethodInvoker)delegate { PP2.Checked = isTake; });
                        break;
                    }
                case 3:
                    {
                        if (isLeft)
                            PL3.BeginInvoke((MethodInvoker)delegate { PL3.Checked = isTake; });
                        else
                            PP3.BeginInvoke((MethodInvoker)delegate { PP3.Checked = isTake; });
                        break;
                    }
                case 4:
                    {
                        if (isLeft)
                            PL4.BeginInvoke((MethodInvoker)delegate { PL4.Checked = isTake; });
                        else
                            PP4.BeginInvoke((MethodInvoker)delegate { PP4.Checked = isTake; });
                        break;
                    }
                case 5:
                    {
                        if (isLeft)
                            PL5.BeginInvoke((MethodInvoker)delegate { PL5.Checked = isTake; });
                        else
                            PP5.BeginInvoke((MethodInvoker)delegate { PP5.Checked = isTake; });
                        break;
                    }
            }
            SetLog($"Философ {value}, {(isTake ? "взял" : "положил")} {(isLeft ? "левую" : "правую")} вилку");
        }

        /// <summary>
        /// Метод эмуляции поедания еды философом
        /// </summary>
        /// <param name="value">Номер философа</param>
        /// <param name="countFoodEat">Количество съедаемой еды</param>
        private void Eat(int value, int countFoodEat)
        {
            Random rnd = new Random();
            int sleep = rnd.Next(1000, 5000);
            foodUnits -= countFoodEat;
            SetStatus(value, "Ест");
            SetLog($"Философ {value}, ест еду {sleep} мс.");
            labelFoodUnits.BeginInvoke((MethodInvoker)delegate { labelFoodUnits.Text=$"Едениц еды: {foodUnits}"; });
            Thread.Sleep(sleep);
        }
        #endregion
    }
}
