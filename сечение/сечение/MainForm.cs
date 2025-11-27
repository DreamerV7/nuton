using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;
using OxyPlot.WindowsForms;

namespace GoldenSectionMethod
{
    public partial class MainForm : Form
    {
        private List<double> iterationPoints = new List<double>();
        private List<double> iterationValues = new List<double>();
        private int currentStep = 0;
        private FunctionCalculator calculator = new FunctionCalculator();
        private PlotView plotView;

        public MainForm()
        {
            InitializeComponent();
            InitializePlot();
            AdaptUIForBoundedNewton();
        }

        private bool IsFinite(double x)
        {
            return !double.IsNaN(x) && !double.IsInfinity(x);
        }

        private void AdaptUIForBoundedNewton()
        {
            this.Text = "Метод Ньютона на [a, b] — Поиск локального минимума";
            label1.Text = "Начало a:";
            label2.Text = "Конец b:";
            label2.Visible = true;
            bTextBox.Visible = true;
            aTextBox.Text = "0";
            bTextBox.Text = "5";
            label3.Text = "Точность (ε):";
            epsilonTextBox.Text = "0.0001"; // по |f'(x)|
            toolTip1.SetToolTip(epsilonTextBox, "Критерий останова: |f'(xₖ)| < ε");
        }

        private void InitializePlot()
        {
            plotView = new PlotView();
            plotView.Dock = DockStyle.Fill;
            plotView.Location = new Point(0, 152);
            plotView.Size = new Size(1000, 450);
            plotView.Name = "plotView";
            this.Controls.Add(plotView);
            plotView.Model = CreatePlotModel("Введите функцию и нажмите 'Рассчитать'");
        }

        private PlotModel CreatePlotModel(string title)
        {
            var plotModel = new PlotModel
            {
                Title = title,
                TitleFontSize = 16,
                TitleColor = OxyColors.DarkBlue,
                PlotAreaBorderColor = OxyColors.LightGray,
                PlotAreaBorderThickness = new OxyThickness(1)
            };

            var xAxis = new LinearAxis
            {
                Position = AxisPosition.Bottom,
                Title = "x",
                TitleColor = OxyColors.Black,
                AxislineColor = OxyColors.Black,
                MajorGridlineColor = OxyColors.LightGray,
                MajorGridlineStyle = LineStyle.Dash
            };

            var yAxis = new LinearAxis
            {
                Position = AxisPosition.Left,
                Title = "f(x)",
                TitleColor = OxyColors.Black,
                AxislineColor = OxyColors.Black,
                MajorGridlineColor = OxyColors.LightGray,
                MajorGridlineStyle = LineStyle.Dash
            };

            plotModel.Axes.Add(xAxis);
            plotModel.Axes.Add(yAxis);
            return plotModel;
        }

        private void calculateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Calculate();
        }

        private void Calculate()
        {
            try
            {
                if (!double.TryParse(aTextBox.Text, out double a))
                    throw new ArgumentException("Некорректное значение a");
                if (!double.TryParse(bTextBox.Text, out double b))
                    throw new ArgumentException("Некорректное значение b");
                if (a >= b)
                    throw new ArgumentException("Требуется a < b");
                if (!double.TryParse(epsilonTextBox.Text, out double epsilon) || epsilon <= 0)
                    throw new ArgumentException("Точность ε должна быть > 0");
                if (string.IsNullOrWhiteSpace(functionTextBox.Text))
                    throw new ArgumentException("Функция не может быть пустой");
                if (!calculator.IsFunctionValid(functionTextBox.Text, (a + b) / 2))
                    throw new ArgumentException("Функция недопустима в середине [a, b]");

                iterationPoints.Clear();
                iterationValues.Clear();
                currentStep = 0;

                
                double minX = NewtonMinimizeOnInterval(a, b, epsilon, functionTextBox.Text);
                double minY = calculator.CalculateFunction(minX, functionTextBox.Text);

                resultLabel.Text = $"✓ Минимум на [{a}, {b}]: x = {minX:F8}, f(x) = {minY:F8}, Итераций: {iterationPoints.Count - 1}";
                resultLabel.ForeColor = Color.DarkGreen;

                PlotFunction(a, b, functionTextBox.Text, minX, minY);
            }
            catch (Exception ex)
            {
                resultLabel.Text = $"✗ Ошибка: {ex.Message}";
                resultLabel.ForeColor = Color.DarkRed;
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private double FirstDerivative(double x, string func, double h = 1e-6)
        {
            double fPlus = calculator.CalculateFunction(x + h, func);
            double fMinus = calculator.CalculateFunction(x - h, func);
            return (fPlus - fMinus) / (2.0 * h);
        }

        private double SecondDerivative(double x, string func, double h = 1e-5)
        {
            double f0 = calculator.CalculateFunction(x, func);
            double fPlus = calculator.CalculateFunction(x + h, func);
            double fMinus = calculator.CalculateFunction(x - h, func);
            return (fPlus - 2.0 * f0 + fMinus) / (h * h);
        }

       
        private double NewtonMinimizeOnInterval(double a, double b, double epsilon, string functionText, int maxIter = 50)
        {
            
            double x = (a + b) / 2.0;

            
            double fx = calculator.CalculateFunction(x, functionText);
            iterationPoints.Add(x);
            iterationValues.Add(fx);

            double f1 = FirstDerivative(x, functionText);
            double f2;

            
            for (int k = 0; k < maxIter; k++)
            {
                if (Math.Abs(f1) < epsilon)
                {
                    return x; 
                }

                f2 = SecondDerivative(x, functionText);
                if (Math.Abs(f2) < 1e-10)
                {
                   
                    return SelectBestAmong(a, x, b, functionText);
                }

                double xNew = x - f1 / f2;

               
                if (xNew < a || xNew > b)
                {
                    return SelectBestAmong(a, x, b, functionText);
                }

               
                x = xNew;
                fx = calculator.CalculateFunction(x, functionText);
                f1 = FirstDerivative(x, functionText);

                iterationPoints.Add(x);
                iterationValues.Add(fx);
            }

            
            return SelectBestAmong(a, x, b, functionText);
        }

       
        private double SelectBestAmong(double a, double x, double b, string func)
        {
            double fa = calculator.CalculateFunction(a, func);
            double fx = calculator.CalculateFunction(x, func);
            double fb = calculator.CalculateFunction(b, func);

            double bestX = a;
            double bestF = fa;

            if (fx < bestF) { bestF = fx; bestX = x; }
            if (fb < bestF) { bestX = b; }

            
            if (iterationPoints.Count == 0 || iterationPoints[0] != a)
            {
                iterationPoints.Insert(0, a);
                iterationValues.Insert(0, fa);
            }
            if (iterationPoints.Count < 2 || iterationPoints[iterationPoints.Count - 1] != b)
            {
                iterationPoints.Add(b);
                iterationValues.Add(fb);
            }

            return bestX;
        }

        private void PlotFunction(double a, double b, string functionText, double minX, double minY)
        {
            try
            {
                var plotModel = CreatePlotModel($"f(x) = {functionText} на [{a}, {b}]");

                var functionSeries = new LineSeries
                {
                    Title = "f(x)",
                    Color = OxyColors.Blue,
                    StrokeThickness = 2
                };

                int pointsCount = 400;
                for (int i = 0; i <= pointsCount; i++)
                {
                    double x = a + i * (b - a) / pointsCount;
                    try
                    {
                        double y = calculator.CalculateFunction(x, functionText);
                        if (IsFinite(y))
                        {
                            functionSeries.Points.Add(new DataPoint(x, y));
                        }
                    }
                    catch { }
                }
                plotModel.Series.Add(functionSeries);

                
                if (iterationPoints.Count > 0)
                {
                    var iterSeries = new ScatterSeries
                    {
                        Title = "Итерации xₖ",
                        MarkerType = MarkerType.Circle,
                        MarkerSize = 6,
                        MarkerFill = OxyColors.Green,
                        MarkerStroke = OxyColors.DarkGreen
                    };

                    foreach (var pt in iterationPoints)
                    {
                        if (pt >= a && pt <= b)
                        {
                            double y = calculator.CalculateFunction(pt, functionText);
                            if (IsFinite(y))
                                iterSeries.Points.Add(new ScatterPoint(pt, y));
                        }
                    }
                    plotModel.Series.Add(iterSeries);
                }

               
                var boundsSeries = new ScatterSeries
                {
                    Title = "Границы [a, b]",
                    MarkerType = MarkerType.Square,
                    MarkerSize = 8,
                    MarkerFill = OxyColors.Orange,
                    MarkerStroke = OxyColors.DarkOrange
                };
                double fa = calculator.CalculateFunction(a, functionText);
                double fb = calculator.CalculateFunction(b, functionText);
                if (IsFinite(fa)) boundsSeries.Points.Add(new ScatterPoint(a, fa));
                if (IsFinite(fb)) boundsSeries.Points.Add(new ScatterPoint(b, fb));
                plotModel.Series.Add(boundsSeries);

               
                if (IsFinite(minX) && IsFinite(minY))
                {
                    var minPoint = new ScatterSeries
                    {
                        Title = "Найденный минимум",
                        MarkerType = MarkerType.Circle,
                        MarkerSize = 12,
                        MarkerFill = OxyColors.Red,
                        MarkerStroke = OxyColors.DarkRed,
                        MarkerStrokeThickness = 2
                    };
                    minPoint.Points.Add(new ScatterPoint(minX, minY));
                    plotModel.Series.Add(minPoint);
                }

                plotView.Model = plotModel;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка построения графика: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void clearToolStripMenuItem_Click(object sender, EventArgs e)
        {
            aTextBox.Text = "0";
            bTextBox.Text = "5";
            epsilonTextBox.Text = "0.0001";
            functionTextBox.Text = "pow(x,2) - 4*x + 4";
            resultLabel.Text = "Результат:";
            resultLabel.ForeColor = Color.Black;

            iterationPoints.Clear();
            iterationValues.Clear();
            currentStep = 0;

            plotView.Model = CreatePlotModel("Введите функцию и нажмите 'Рассчитать'");
        }

        private void stepByStepToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (iterationPoints.Count == 0)
            {
                MessageBox.Show("Сначала выполните расчёт", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (currentStep < iterationPoints.Count)
            {
                double a = double.Parse(aTextBox.Text);
                double b = double.Parse(bTextBox.Text);
                string func = functionTextBox.Text;
                double finalX = iterationPoints[iterationPoints.Count - 1];
                double finalY = iterationValues[iterationValues.Count - 1];

                var origPoints = new List<double>(iterationPoints);
                var origValues = new List<double>(iterationValues);

                int take = Math.Min(currentStep + 1, iterationPoints.Count);
                iterationPoints = iterationPoints.GetRange(0, take);
                iterationValues = iterationValues.GetRange(0, take);

                PlotFunction(a, b, func, finalX, finalY);

                iterationPoints = origPoints;
                iterationValues = origValues;

                double x = iterationPoints[currentStep];
                double y = iterationValues[currentStep];
                resultLabel.Text = $"Шаг {currentStep + 1}/{iterationPoints.Count}: x = {x:F8}, f(x) = {y:F8}";
                resultLabel.ForeColor = Color.DarkBlue;

                currentStep++;

                if (currentStep == iterationPoints.Count)
                {
                    MessageBox.Show("Достигнут минимум", "Завершено", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Все шаги просмотрены", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void functionTextBox_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(functionTextBox.Text))
            {
                try
                {
                    calculator.CalculateFunction(1.0, functionTextBox.Text);
                    functionTextBox.BackColor = Color.White;
                    functionTextBox.ForeColor = Color.Black;
                }
                catch
                {
                    functionTextBox.BackColor = Color.LightPink;
                    functionTextBox.ForeColor = Color.DarkRed;
                }
            }
            else
            {
                functionTextBox.BackColor = Color.White;
                functionTextBox.ForeColor = Color.Black;
            }
        }

        private void helpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string helpText = @"МЕТОД НЬЮТОНА НА [a, b]
Формула: xₖ₊₁ = xₖ − f′(xₖ)/f″(xₖ)

✅ Особенности реализации:
• Критерий останова: |f′(xₖ)| < ε
• Если xₖ выходит за [a, b] → выбирается min{ f(a), f(xₖ), f(b) }
• Начальное приближение: x₀ = (a + b)/2

🔢 Поддержка: x, +, −, *, /, ^, sin, cos, tan, exp, log, sqrt, abs, pow, pi, e

📌 Примеры:
pow(x-2,2)            → [0,5] → x=2
x^2 + 10*sin(x)       → [0,4] → x≈2.852
exp(-x) + x           → [-1,2] → x=0

❗ Метод может выбрать границу, если минимум вне [a,b].";
            MessageBox.Show(helpText, "Справка: Метод Ньютона на [a,b]", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}