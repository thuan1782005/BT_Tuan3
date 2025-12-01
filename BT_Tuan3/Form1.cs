using System;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace BT_Tuan3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            // Thiết lập cấu hình ListView khi Form khởi tạo
            SetupListView();
        }

        // Phương thức để cấu hình ListView (cột, chế độ xem)
        private void SetupListView()
        {
            // Bắt buộc: Đặt View thành Details để hiển thị dạng bảng/cột
            listView1.View = View.Details;
            // Cho phép chọn cả hàng
            listView1.FullRowSelect = true;
            // Hiển thị đường lưới (Tùy chọn)
            listView1.GridLines = true;

            // Cấu hình các cột (Chỉ cần thiết nếu bạn chưa thiết lập trong Designer)
            if (listView1.Columns.Count == 0)
            {
                listView1.Columns.Add("Last Name", 120);
                listView1.Columns.Add("First Name", 120);
                listView1.Columns.Add("Phone", 100);
            }
        }

        // --- 1. XỬ LÝ NÚT "Add Name" (button1_Click) ---
        // Lấy thông tin từ TextBox thêm vào ListView
        private void button1_Click(object sender, EventArgs e)
        {
            // Lấy dữ liệu
            string lastName = txtLastName.Text.Trim();
            string firstName = txtFirstName.Text.Trim();
            string phone = txtPhone.Text.Trim();

            // Kiểm tra tối thiểu: phải có Họ
            if (string.IsNullOrEmpty(lastName))
            {
                MessageBox.Show("Vui lòng nhập Họ (Last Name).", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLastName.Focus();
                return;
            }

            // Tạo ListViewItem: Last Name là Text chính (index 0)
            ListViewItem item = new ListViewItem(lastName);

            // Thêm SubItems theo thứ tự cột: First Name (index 1), Phone (index 2)
            item.SubItems.Add(firstName);
            item.SubItems.Add(phone);

            // Thêm icon nếu đã liên kết ImageList
            // item.ImageIndex = 0; // Bỏ comment nếu bạn đã setup ImageList

            // Thêm vào ListView
            listView1.Items.Add(item);

            // Xóa TextBox
            txtLastName.Clear();
            txtFirstName.Clear();
            txtPhone.Clear();
            txtLastName.Focus();
        }

        // --- 2. XỬ LÝ SỰ KIỆN CLICK CHUỘT VÀO LISTVIEW (listView1_SelectedIndexChanged) ---
        // Dữ liệu sẽ hiển thị ngược lên các TextBox
        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Đảm bảo có mục nào đó được chọn
            if (listView1.SelectedItems.Count > 0)
            {
                // Lấy đối tượng ListViewItem đang được chọn
                ListViewItem selectedItem = listView1.SelectedItems[0];

                // Hiển thị dữ liệu ngược lên TextBox

                // Last Name (Text chính, index 0)
                txtLastName.Text = selectedItem.Text;

                // First Name (SubItem index 1)
                txtFirstName.Text = selectedItem.SubItems[1].Text;

                // Phone (SubItem index 2)
                txtPhone.Text = selectedItem.SubItems[2].Text;
            }
        }

        // Giữ nguyên các hàm khác (Form_Load, label_Click, TextChanged) nếu chúng đã được tạo
        private void Form1_Load(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void txtPhone_TextChanged(object sender, EventArgs e) { }
        private void txtFirstName_TextChanged(object sender, EventArgs e) { }
        private void txtLastName_TextChanged(object sender, EventArgs e) { }

        private void btn_AddName_Click(object sender, EventArgs e)
        {
            // Lấy dữ liệu
            string lastName = txtLastName.Text.Trim();
            string firstName = txtFirstName.Text.Trim();
            string phone = txtPhone.Text.Trim();

            // Kiểm tra tối thiểu: phải có Họ
            if (string.IsNullOrEmpty(lastName))
            {
                MessageBox.Show("Vui lòng nhập Họ (Last Name).", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLastName.Focus();
                return;
            }

            // Tạo ListViewItem: Last Name là Text chính (index 0)
            ListViewItem item = new ListViewItem(lastName);

            // Thêm SubItems theo thứ tự cột: First Name (index 1), Phone (index 2)
            item.SubItems.Add(firstName);
            item.SubItems.Add(phone);

            // Thêm icon nếu đã liên kết ImageList
            // item.ImageIndex = 0; // Bỏ comment nếu bạn đã setup ImageList

            // Thêm vào ListView
            listView1.Items.Add(item);

            // Xóa TextBox
            txtLastName.Clear();
            txtFirstName.Clear();
            txtPhone.Clear();
            txtLastName.Focus();
        }
    }
}