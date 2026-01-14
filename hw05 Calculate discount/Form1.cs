namespace hw05_Calculate_discount
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void btnCalculate_Click_1(object sender, EventArgs e)
        {
            decimal amount;

            // ตรวจสอบข้อมูล
            if (!decimal.TryParse(txtAmount.Text, out amount))
            {
                MessageBox.Show("กรุณากรอกยอดซื้อเป็นตัวเลข");
                return;
            }

            if (amount < 0)
            {
                MessageBox.Show("ยอดซื้อต้องไม่ติดลบ");
                return;
            }

            // สร้าง Object จาก Class
            DiscountCalculator dc =
                new DiscountCalculator(amount, chkMember.Checked);

            dc.Calculate();

            // แสดงผล
            lblResult.Text =
                $"ยอดซื้อ: {dc.PurchaseAmount:N2} บาท" +Environment.NewLine+
                $"ระดับส่วนลด: {dc.DiscountLevel}" + Environment.NewLine +
                $"ส่วนลดรวม: {dc.DiscountPercent}%" + Environment.NewLine +
                $"ส่วนลดที่ได้รับ: {dc.DiscountAmount:N2} บาท" + Environment.NewLine +
                $"ราคาที่ต้องจ่าย: {dc.NetPrice:N2} บาท" + Environment.NewLine;

            if (!string.IsNullOrEmpty(dc.Suggestion))
            {
                lblResult.Text += $"แนะนำ: {dc.Suggestion}";
            }
        }
    }
}
