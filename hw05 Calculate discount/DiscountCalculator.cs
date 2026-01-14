using System;
using System.Collections.Generic;
using System.Text;

namespace hw05_Calculate_discount
{
    internal class DiscountCalculator
    {
        // ===== Properties =====
        public decimal PurchaseAmount;  //เก็บยอดซื้อ
        public bool IsMember;           //เก็บสถานะสมาชิก
        public string DiscountLevel;    //เก็บระดับส่วนลด
        public decimal DiscountPercent; //เก็บเปอร์เซ็นต์ส่วนลด
        public decimal DiscountAmount;  //เก็บจำนวนเงินส่วนลด
        public decimal NetPrice;        //เก็บราคาสุทธิหลังหักส่วนลด
        public string Suggestion;       //เก็บข้อความแนะนำ

        // ===== Constructor =====
        public DiscountCalculator(decimal purchaseAmount, bool isMember)
        {
            PurchaseAmount = purchaseAmount;    //กำหนดยอดซื้อ
            IsMember = isMember;                //กำหนดสถานะสมาชิก
        }

        // ===== Method =====
        public void Calculate()
        {
            DiscountPercent = 0;
            DiscountLevel = "ไม่ได้รับส่วนลด";
            Suggestion = "";

            if (PurchaseAmount >= 5000)
            {
                DiscountLevel = "Platinum";
                DiscountPercent = 20;
            }
            else if (PurchaseAmount >= 3000)
            {
                DiscountLevel = "Gold";
                DiscountPercent = 15;
            }
            else if (PurchaseAmount >= 1000)
            {
                DiscountLevel = "Silver";
                DiscountPercent = 10;
            }
            else if (PurchaseAmount >= 500)
            {
                DiscountLevel = "Bronze";
                DiscountPercent = 5;
            }

            // ส่วนลดสมาชิก
            if (IsMember && PurchaseAmount >= 500)
            {
                DiscountPercent += 5;
            }

            // คำนวณเงิน
            DiscountAmount = PurchaseAmount * DiscountPercent / 100;
            NetPrice = PurchaseAmount - DiscountAmount;

            // ข้อความแนะนำ
            SuggestNextDiscount();
        }

        private void SuggestNextDiscount()
        {
            if (PurchaseAmount < 500)
                Suggestion = $"ซื้อเพิ่มอีก {(500 - PurchaseAmount):N2} บาท รับส่วนลด 5%";
            else if (PurchaseAmount < 1000)
                Suggestion = $"ซื้อเพิ่มอีก {(1000 - PurchaseAmount):N2} บาท รับส่วนลด 10%";
            else if (PurchaseAmount < 3000)
                Suggestion = $"ซื้อเพิ่มอีก {(3000 - PurchaseAmount):N2} บาท รับส่วนลด 15%";
            else if (PurchaseAmount < 5000)
                Suggestion = $"ซื้อเพิ่มอีก {(5000 - PurchaseAmount):N2} บาท รับส่วนลด 20%";
        }
    }
}
