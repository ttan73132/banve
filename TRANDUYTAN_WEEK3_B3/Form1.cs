using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace TRANDUYTAN_WEEK3_B3
{
    public partial class Form1 : Form
    {
        // Định nghĩa giá vé cho từng dãy ghế (theo row)
        private int[] ticketPrices = { 30000, 40000, 50000, 80000 };

        public Form1()
        {
            InitializeComponent();
            CreateSeatingLayout();
        }

        // Hàm tạo các nút ghế trong Panel
        private void CreateSeatingLayout()
        {
            int seatCount = 20;   // Tổng số ghế
            int seatWidth = 60;   // Chiều rộng mỗi ghế
            int seatHeight = 40;  // Chiều cao mỗi ghế
            int seatsPerRow = 5;  // Số ghế mỗi hàng

            for (int i = 0; i < seatCount; i++)
            {
                Button seatButton = new Button();
                seatButton.Width = seatWidth;
                seatButton.Height = seatHeight;
                seatButton.Text = (i + 1).ToString();
                seatButton.Tag = i;  // Lưu chỉ số ghế
                seatButton.BackColor = Color.White;

                // Vị trí
                int row = i / seatsPerRow;
                int col = i % seatsPerRow;
                seatButton.Location = new Point(col * (seatWidth + 5), row * (seatHeight + 5));

                // Sự kiện click
                seatButton.Click += new EventHandler(btnChooseASeat);

                // Thêm vào Panel
                p1.Controls.Add(seatButton);
            }
        }

        // Xử lý chọn/hủy chọn ghế
        private void btnChooseASeat(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn.BackColor == Color.White)
                btn.BackColor = Color.Blue;   // Chọn
            else if (btn.BackColor == Color.Blue)
                btn.BackColor = Color.White;  // Hủy chọn
            else if (btn.BackColor == Color.Yellow)
                MessageBox.Show("Ghế đã được bán!!");

            TinhTien(); // cập nhật tổng tiền
        }

        // Tính tổng tiền cho các ghế đang chọn
        private void TinhTien()
        {
            int total = 0;
            foreach (Button btn in p1.Controls.OfType<Button>())
            {
                if (btn.BackColor == Color.Blue) // ghế đang chọn
                {
                    int index = (int)btn.Tag;
                    int row = index / 5; // 5 ghế mỗi hàng
                    total += ticketPrices[row];
                }
            }
            textBox1.Text = total.ToString();
        }

        // Nút Bán vé
        private void button1_Click(object sender, EventArgs e)
        {
            foreach (Button btn in p1.Controls.OfType<Button>())
            {
                if (btn.BackColor == Color.Blue) // ghế đang chọn
                    btn.BackColor = Color.Yellow; // bán xong
            }
            TinhTien();
            MessageBox.Show("Đã bán vé thành công!");
        }

        // Nút Hủy chọn
        private void button2_Click(object sender, EventArgs e)
        {
            foreach (Button btn in p1.Controls.OfType<Button>())
            {
                if (btn.BackColor == Color.Blue) // đang chọn
                    btn.BackColor = Color.White; // trả về
            }
            TinhTien();
        }

     
        private void button3_Click(object sender, EventArgs e)
        {
            foreach (Button btn in p1.Controls.OfType<Button>())
            {
                btn.BackColor = Color.White;
            }
            TinhTien();
        }
    }
}
