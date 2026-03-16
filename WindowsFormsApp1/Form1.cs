using System;
using System.Collections.Generic;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        class Vector
        {
            private double[] _data;
            private int _dim;

            // Конструктор
            public Vector(double[] arr)
            {
                _dim = arr.Length;
                _data = new double[_dim];
                Array.Copy(arr, _data, _dim);
            }

            // Конструктор копіювання
            public Vector(Vector other)
            {
                _dim = other._dim;
                _data = new double[_dim];
                Array.Copy(other._data, _data, _dim);
            }

            // Деструктор
            ~Vector() { _data = null; }

            public int Dimension => _dim;

            // Отримати / змінити елемент
            public double GetElement(int i) => _data[i];
            public void SetElement(int i, double val) { _data[i] = val; }

            // Довжина вектора
            public double Length()
            {
                double sum = 0;
                foreach (double x in _data) sum += x * x;
                return Math.Sqrt(sum);
            }

            // Додавання
            public Vector Add(Vector o)
            {
                if (_dim != o._dim) throw new Exception("Різна розмірність");
                double[] r = new double[_dim];
                for (int i = 0; i < _dim; i++) r[i] = _data[i] + o._data[i];
                return new Vector(r);
            }

            // Віднімання
            public Vector Subtract(Vector o)
            {
                if (_dim != o._dim) throw new Exception("Різна розмірність");
                double[] r = new double[_dim];
                for (int i = 0; i < _dim; i++) r[i] = _data[i] - o._data[i];
                return new Vector(r);
            }

            // Скалярне множення
            public double DotProduct(Vector o)
            {
                if (_dim != o._dim) throw new Exception("Різна розмірність");
                double sum = 0;
                for (int i = 0; i < _dim; i++) sum += _data[i] * o._data[i];
                return sum;
            }

            // Множення на число
            public Vector MultiplyByScalar(double k)
            {
                double[] r = new double[_dim];
                for (int i = 0; i < _dim; i++) r[i] = _data[i] * k;
                return new Vector(r);
            }

            public override string ToString()
                => "(" + string.Join("; ", _data) + ")";
        }

        // ─── Допоміжний метод виводу ─────────────────────────────────
        void Print(string text) => textBox2.AppendText(text + "\r\n");
        void PrintLine() => Print("─────────────────────────────────────");

        public Form1()
        {
            InitializeComponent();
            textBox2.Multiline = true;
            textBox2.ScrollBars = ScrollBars.Vertical;
            textBox2.Font = new System.Drawing.Font("Courier New", 9f);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox2.Clear();

            // ── 1. Зчитування ────────────────────────────────────────
            var vectorList = new List<Vector>();
            foreach (string line in textBox1.Lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] parts = line.Split(new[] { ' ', '\t' },
                    StringSplitOptions.RemoveEmptyEntries);
                var nums = new List<double>();
                foreach (var p in parts)
                    if (double.TryParse(p,
                        System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture,
                        out double v))
                        nums.Add(v);
                if (nums.Count > 0)
                    vectorList.Add(new Vector(nums.ToArray()));
            }

            if (vectorList.Count == 0)
            {
                Print("Немає даних для обробки.");
                return;
            }

            Vector[] vectors = vectorList.ToArray();

            // ── 2. До сортування ─────────────────────────────────────
            PrintLine();
            Print("  ДО СОРТУВАННЯ:");
            PrintLine();
            for (int i = 0; i < vectors.Length; i++)
                Print($"  V{i + 1} = {vectors[i],25}   |V| = {vectors[i].Length(),8:F4}");

            // ── 3. Сортування за спаданням довжини ───────────────────
            Array.Sort(vectors, (a, b) => b.Length().CompareTo(a.Length()));

            PrintLine();
            Print("  ПІСЛЯ СОРТУВАННЯ (спадання |V|):");
            PrintLine();
            for (int i = 0; i < vectors.Length; i++)
                Print($"  {i + 1}. {vectors[i],25}   |V| = {vectors[i].Length(),8:F4}");

            // ── 4. Операції над першими двома векторами ───────────────
            if (vectors.Length >= 2)
            {
                Vector A = vectors[0];
                Vector B = vectors[1];

                PrintLine();
                Print("  ОПЕРАЦІЇ  (V1 та V2 після сортування):");
                PrintLine();
                Print($"  A = {A}");
                Print($"  B = {B}");
                Print("");

                if (A.Dimension == B.Dimension)
                {
                    Print($"  A + B        = {A.Add(B)}");
                    Print($"  A - B        = {A.Subtract(B)}");
                    Print($"  A · B        = {A.DotProduct(B):F4}");
                }
                else
                {
                    Print("  A+B, A-B, A·B — неможливо (різна розмірність)");
                }

                Print($"  A * 2        = {A.MultiplyByScalar(2)}");
                Print($"  |A|          = {A.Length():F4}");
                Print($"  |B|          = {B.Length():F4}");

                // Конструктор копіювання + SetElement
                PrintLine();
                Print("  КОНСТРУКТОР КОПІЮВАННЯ:");
                Vector copy = new Vector(A);
                Print($"  Копія A      = {copy}");
                copy.SetElement(0, 999);
                Print($"  Після зміни  = {copy}");
                Print($"  Оригінал A   = {A}       (незмінений)");
            }

            PrintLine();
            Print("  ГОТОВО.");
            PrintLine();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
        }
    }
}