namespace Bai01
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCong_Click(object sender, EventArgs e)
        {
            double a, b;

            if (double.TryParse(txtSo1.Text, out a) &&
                double.TryParse(txtSo2.Text, out b))
            {
                double kq = a + b;
                lblKetQua.Text = kq.ToString();

                lstLichSu.Items.Add(a + " + " + b + " = " + kq);
            }
            else
            {
                MessageBox.Show("Vui lòng nhập hai số hợp lệ!");
            }
        }

        private void btnTru_Click(object sender, EventArgs e)
        {
            double a, b;

            if (double.TryParse(txtSo1.Text, out a) &&
                double.TryParse(txtSo2.Text, out b))
            {
                double kq = a - b;
                lblKetQua.Text = kq.ToString();

                lstLichSu.Items.Add(a + " - " + b + " = " + kq);
            }
            else
            {
                MessageBox.Show("Vui lòng nhập hai số hợp lệ!");
            }
        }

        private void btnNhan_Click(object sender, EventArgs e)
        {
            double a, b;

            if (double.TryParse(txtSo1.Text, out a) &&
                double.TryParse(txtSo2.Text, out b))
            {
                double kq = a * b;
                lblKetQua.Text = kq.ToString();

                lstLichSu.Items.Add(a + " x " + b + " = " + kq);
            }
            else
            {
                MessageBox.Show("Vui lòng nhập hai số hợp lệ!");
            }
        }

        private void btnChia_Click(object sender, EventArgs e)
        {
            double a, b;

            if (double.TryParse(txtSo1.Text, out a) &&
                double.TryParse(txtSo2.Text, out b))
            {
                if (b == 0)
                {
                    MessageBox.Show("Không thể chia cho 0!");
                    return;
                }

                double kq = a / b;
                lblKetQua.Text = kq.ToString();

                lstLichSu.Items.Add(a + " / " + b + " = " + kq);
            }
            else
            {
                MessageBox.Show("Vui lòng nhập hai số hợp lệ!");
            }
        }

        private void btnXoaLichSu_Click(object sender, EventArgs e)
        {
            lstLichSu.Items.Clear();
            lblKetQua.Text = "";
            txtSo1.Clear();
            txtSo2.Clear();
        }

        private void lblKetQua_Click(object sender, EventArgs e)
        {

        }
    }
}
