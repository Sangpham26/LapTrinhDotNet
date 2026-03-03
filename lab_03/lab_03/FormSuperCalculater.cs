using System; // Thư viện hệ thống cơ bản
using System.Globalization; // Dùng để xử lý định dạng số (InvariantCulture)
using System.Windows.Forms; // Thư viện Windows Forms

namespace lab_03 // Namespace của project
{
    public partial class FormSuperCalculater : Form // Lớp Form kế thừa từ Form
    {
        // ===== CÁC BIẾN TRẠNG THÁI CỦA MÁY TÍNH =====
        private string _currentInput = "0";   // Chuỗi đang hiển thị trên màn hình
        private double? _accumulator;         // Giá trị tạm lưu (số thứ nhất)
        private string? _pendingOperator;     // Phép toán đang chờ thực hiện (+ - * /)
        private bool _resetOnNextDigit;       // Cờ kiểm tra có reset khi nhập số mới hay không

        public FormSuperCalculater()
        {
            InitializeComponent(); // Khởi tạo control
            WireEvents();          // Gán sự kiện cho các nút
        }

        private void FormSuperCalculater_Load(object sender, EventArgs e)
        {
            UpdateDisplay(); // Cập nhật màn hình khi Form load
        }

        // ===== GÁN SỰ KIỆN CHO CÁC NÚT =====
        private void WireEvents()
        {
            // Gán sự kiện cho các nút số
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

            btnDot.Click += (_, _) => AppendDot();        // Nút dấu chấm
            btnCongTru.Click += (_, _) => ToggleSign();  // Nút đổi dấu +/- 
            btnClear.Click += (_, _) => ClearAll();      // Nút C (Clear)

            btnCong.Click += (_, _) => SetOperator("+"); // Nút cộng
            btnTru.Click += (_, _) => SetOperator("-");  // Nút trừ
            btnNhan.Click += (_, _) => SetOperator("*"); // Nút nhân
            btnChia.Click += (_, _) => SetOperator("/"); // Nút chia

            btnOutput.Click += (_, _) => ComputeResult(); // Nút =
        }

        // ===== THÊM CHỮ SỐ =====
        private void AppendDigit(string digit)
        {
            // Nếu vừa bấm phép toán hoặc = thì reset số
            if (_resetOnNextDigit)
            {
                _currentInput = "0";
                _resetOnNextDigit = false;
            }

            // Nếu đang là 0 thì thay bằng số mới, ngược lại nối thêm
            _currentInput = _currentInput == "0" ? digit : _currentInput + digit;

            UpdateDisplay(); // Cập nhật màn hình
        }

        // ===== THÊM DẤU CHẤM =====
        private void AppendDot()
        {
            if (_resetOnNextDigit)
            {
                _currentInput = "0";
                _resetOnNextDigit = false;
            }

            // Chỉ thêm dấu chấm nếu chưa có
            if (!_currentInput.Contains(".", StringComparison.Ordinal))
            {
                _currentInput += ".";
                UpdateDisplay();
            }
        }

        // ===== ĐỔI DẤU (+/-) =====
        private void ToggleSign()
        {
            if (_currentInput == "0") // Nếu là 0 thì không đổi
            {
                return;
            }

            // Nếu đã có dấu - thì bỏ đi, nếu chưa thì thêm vào
            _currentInput = _currentInput.StartsWith("-", StringComparison.Ordinal)
                ? _currentInput[1..]
                : "-" + _currentInput;

            UpdateDisplay();
        }

        // ===== RESET TOÀN BỘ =====
        private void ClearAll()
        {
            _currentInput = "0";  // Reset màn hình
            _accumulator = null;  // Xóa số tạm
            _pendingOperator = null; // Xóa phép toán chờ
            _resetOnNextDigit = false; // Tắt cờ reset
            UpdateDisplay();
        }

        // ===== CHỌN PHÉP TOÁN =====
        private void SetOperator(string op)
        {
            // Chuyển chuỗi nhập thành số
            if (!double.TryParse(_currentInput, NumberStyles.Any, CultureInfo.InvariantCulture, out var value))
            {
                return;
            }

            // Nếu chưa có giá trị tạm thì lưu lại
            if (_accumulator is null)
            {
                _accumulator = value;
            }
            else if (_pendingOperator is not null)
            {
                // Nếu đã có phép toán trước đó thì tính trước
                _accumulator = PerformOperation(_accumulator.Value, value, _pendingOperator);
            }

            _pendingOperator = op; // Lưu phép toán mới
            _resetOnNextDigit = true; // Chuẩn bị nhập số mới
            UpdateDisplay();
        }

        // ===== TÍNH KẾT QUẢ (=) =====
        private void ComputeResult()
        {
            if (_pendingOperator is null || _accumulator is null)
            {
                return; // Không có phép toán thì thoát
            }

            if (!double.TryParse(_currentInput, NumberStyles.Any, CultureInfo.InvariantCulture, out var value))
            {
                return;
            }

            var result = PerformOperation(_accumulator.Value, value, _pendingOperator);

            _currentInput = FormatNumber(result); // Format kết quả
            _accumulator = null; // Reset bộ nhớ
            _pendingOperator = null;
            _resetOnNextDigit = true;
            UpdateDisplay();
        }

        // ===== THỰC HIỆN PHÉP TOÁN =====
        private static double PerformOperation(double left, double right, string op)
        {
            return op switch
            {
                "+" => left + right,
                "-" => left - right,
                "*" => left * right,
                "/" => right == 0 ? double.NaN : left / right, // Chia 0 trả về NaN
                _ => right
            };
        }

        // ===== ĐỊNH DẠNG KẾT QUẢ =====
        private static string FormatNumber(double value)
        {
            return double.IsNaN(value) || double.IsInfinity(value)
                ? "Lỗi" // Nếu lỗi toán học
                : value.ToString("G15", CultureInfo.InvariantCulture);
            // Hiển thị tối đa 15 chữ số có nghĩa
        }

        // ===== CẬP NHẬT MÀN HÌNH =====
        private void UpdateDisplay()
        {
            textBox1.Text = _currentInput; // Hiển thị lên textbox
        }

        private void btnOutput_Click(object sender, EventArgs e)
        {
            // (Để trống vì đã gán sự kiện bằng WireEvents)
        }
    }
}