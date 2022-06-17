using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DiningPhilosophers.Models
{
    public class Philosopher
    {
        #region Properties
        /// <summary>
        /// Объект потока
        /// </summary>
        public Thread Thread { get; set; }

        /// <summary>
        /// Левая вилка
        /// </summary>
        public Mutex LeftHand { get; set; }

        /// <summary>
        /// Правая вилка
        /// </summary>
        public Mutex RightHand { get; set; }
        #endregion
    }
}
