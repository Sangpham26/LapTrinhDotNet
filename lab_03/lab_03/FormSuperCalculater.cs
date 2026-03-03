using System;
using System.Globalization;
using System.Windows.Forms;

namespace lab_03
{
    public partial class FormSuperCalculater : Form
    {
        private string _currentInput = "0";
        private double? _accumulator;
        private string? _pendingOperator;
        private bool _resetOnNextDigit;

        public FormSuperCalculater()
        {
            InitializeComponent();
            WireEvents();
        }

        private void FormSuperCalculater_Load(object sender, EventArgs e)
        {
            UpdateDisplay();
        }

        private void WireEvents()
        {
            btn0.Click += (_, _) => AppendDigit("0");
            btn1.Click += (_, _) => AppendDigit("1");
            btn2.Click += (_, _) => AppendDigit("2");
            btn3.Click += (_, _) => AppendDigit("3");
            btn4.Click += (_, _) => AppendDigit("4");
            btn5.Click += (_, _) => AppendDigit("5");
            btn6.Click += (_, _) => AppendDigit("6");
            btn7.Click += (_, _) => AppendDigit("7");
            btn8.Click += (_, _) => AppendDigit("8");
            btn9.Click += (_, _) => AppendDigit("9");

            btnDot.Click += (_, _) => AppendDot();
            btnCongTru.Click += (_, _) => ToggleSign();
            btnClear.Click += (_, _) => ClearAll();

            btnCong.Click += (_, _) => SetOperator("+");
            btnTru.Click += (_, _) => SetOperator("-");
            btnNhan.Click += (_, _) => SetOperator("*");
            btnChia.Click += (_, _) => SetOperator("/"); // nút '%' dùng cho phép chia

            btnOutput.Click += (_, _) => ComputeResult();
        }

        private void AppendDigit(string digit)
        {
            if (_resetOnNextDigit)
            {
                _currentInput = "0";
                _resetOnNextDigit = false;
            }

            _currentInput = _currentInput == "0" ? digit : _currentInput + digit;
            UpdateDisplay();
        }

        private void AppendDot()
        {
            if (_resetOnNextDigit)
            {
                _currentInput = "0";
                _resetOnNextDigit = false;
            }

            if (!_currentInput.Contains(".", StringComparison.Ordinal))
            {
                _currentInput += ".";
                UpdateDisplay();
            }
        }

        private void ToggleSign()
        {
            if (_currentInput == "0")
            {
                return;
            }

            _currentInput = _currentInput.StartsWith("-", StringComparison.Ordinal)
                ? _currentInput[1..]
                : "-" + _currentInput;
            UpdateDisplay();
        }

        private void ClearAll()
        {
            _currentInput = "0";
            _accumulator = null;
            _pendingOperator = null;
            _resetOnNextDigit = false;
            UpdateDisplay();
        }

        private void SetOperator(string op)
        {
            if (!double.TryParse(_currentInput, NumberStyles.Any, CultureInfo.InvariantCulture, out var value))
            {
                return;
            }

            if (_accumulator is null)
            {
                _accumulator = value;
            }
            else if (_pendingOperator is not null)
            {
                _accumulator = PerformOperation(_accumulator.Value, value, _pendingOperator);
            }

            _pendingOperator = op;
            _resetOnNextDigit = true;
            UpdateDisplay();
        }

        private void ComputeResult()
        {
            if (_pendingOperator is null || _accumulator is null)
            {
                return;
            }

            if (!double.TryParse(_currentInput, NumberStyles.Any, CultureInfo.InvariantCulture, out var value))
            {
                return;
            }

            var result = PerformOperation(_accumulator.Value, value, _pendingOperator);
            _currentInput = FormatNumber(result);
            _accumulator = null;
            _pendingOperator = null;
            _resetOnNextDigit = true;
            UpdateDisplay();
        }

        private static double PerformOperation(double left, double right, string op)
        {
            return op switch
            {
                "+" => left + right,
                "-" => left - right,
                "*" => left * right,
                "/" => right == 0 ? double.NaN : left / right,
                _ => right
            };
        }

        private static string FormatNumber(double value)
        {
            return double.IsNaN(value) || double.IsInfinity(value)
                ? "Lỗi"
                : value.ToString("G15", CultureInfo.InvariantCulture);
        }

        private void UpdateDisplay()
        {
            textBox1.Text = _currentInput;
        }

        private void btnOutput_Click(object sender, EventArgs e)
        {

        }
    }
}
