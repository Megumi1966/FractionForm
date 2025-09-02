namespace FractionForm
{
    public partial class FractionForm : Form
    {
        public FractionForm()
        {
            InitializeComponent();
        }

        private void btnpsA_Click(object sender, EventArgs e)
        {
            try
            {
                int tu = int.Parse(txtTuA.Text);
                int mau = int.Parse(txtMauA.Text);

                Fraction psA = new Fraction(tu, mau);

                lblpsA.Text = psA.ToString(); // Ví dụ: 6/8 → hiển thị 3/4
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnpsB_Click(object sender, EventArgs e)
        {
            try
            {
                int tu = int.Parse(txtTuB.Text);
                int mau = int.Parse(txtMauB.Text);

                Fraction psB = new Fraction(tu, mau);

                lblpsB.Text = psB.ToString(); // Ví dụ: 6/8 → hiển thị 3/4
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btncong_Click(object sender, EventArgs e)
        {
            try
            {
                // Lấy dữ liệu từ textbox
                int tuA = int.Parse(txtTuA.Text);
                int mauA = int.Parse(txtMauA.Text);
                int tuB = int.Parse(txtTuB.Text);
                int mauB = int.Parse(txtMauB.Text);

                // Tạo 2 phân số
                Fraction psA = new Fraction(tuA, mauA);
                Fraction psB = new Fraction(tuB, mauB);

                // Cộng phân số
                Fraction psC = psA.Add(psB);

                // Hiển thị kết quả
                lblpsC.Text = psC.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btntru_Click(object sender, EventArgs e)
        {
            try
            {
                // Lấy dữ liệu từ textbox
                int tuA = int.Parse(txtTuA.Text);
                int mauA = int.Parse(txtMauA.Text);
                int tuB = int.Parse(txtTuB.Text);
                int mauB = int.Parse(txtMauB.Text);

                // Tạo 2 phân số
                Fraction psA = new Fraction(tuA, mauA);
                Fraction psB = new Fraction(tuB, mauB);

                // Thực hiện phép trừ
                Fraction psC = psA.Subtract(psB);

                // Hiển thị kết quả
                lblpsC.Text = psC.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnnhan_Click(object sender, EventArgs e)
        {
            try
            {
                // Lấy dữ liệu từ textbox
                int tuA = int.Parse(txtTuA.Text);
                int mauA = int.Parse(txtMauA.Text);
                int tuB = int.Parse(txtTuB.Text);
                int mauB = int.Parse(txtMauB.Text);

                // Tạo 2 phân số
                Fraction psA = new Fraction(tuA, mauA);
                Fraction psB = new Fraction(tuB, mauB);

                // Thực hiện phép nhân
                Fraction psC = psA.Multiply(psB);

                // Hiển thị kết quả
                lblpsC.Text = psC.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnchia_Click(object sender, EventArgs e)
        {
            try
            {
                // Lấy dữ liệu từ textbox
                int tuA = int.Parse(txtTuA.Text);
                int mauA = int.Parse(txtMauA.Text);
                int tuB = int.Parse(txtTuB.Text);
                int mauB = int.Parse(txtMauB.Text);

                // Tạo 2 phân số
                Fraction psA = new Fraction(tuA, mauA);
                Fraction psB = new Fraction(tuB, mauB);

                // Thực hiện phép chia
                Fraction psC = psA.Divide(psB);

                // Hiển thị kết quả
                lblpsC.Text = psC.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnnghichdao_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(lblpsC.Text))
                {
                    MessageBox.Show("Chưa có phân số để nghịch đảo!");
                    return;
                }

                // Lấy phân số từ lblpsC (ví dụ "3/4")
                string[] parts = lblpsC.Text.Split('/');
                if (parts.Length != 2)
                {
                    MessageBox.Show("Giá trị trên lblpsC không phải là phân số hợp lệ!");
                    return;
                }

                int tu = int.Parse(parts[0]);
                int mau = int.Parse(parts[1]);

                Fraction ps = new Fraction(tu, mau);

                // Nghịch đảo
                Fraction psInverse = ps.Inverse();

                // Hiển thị lại trên lblpsC
                lblpsC.Text = psInverse.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
