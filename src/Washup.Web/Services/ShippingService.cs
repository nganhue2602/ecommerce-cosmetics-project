
using System;

namespace Washup.Web.Services
{
    public class ShippingService
    {
        public decimal CalculateShippingFee(decimal serviceAmount)
        {
            if (serviceAmount < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(serviceAmount),
                    "Giá trị dịch vụ không hợp lệ."
                );
            }

            // Đơn hàng dưới 100.000đ
            if (serviceAmount < 100000m)
            {
                return 30000m;
            }

            // Đơn hàng từ 100.000đ đến dưới 300.000đ
            if (serviceAmount < 300000m)
            {
                return 20000m;
            }

            // Đơn hàng từ 300.000đ trở lên
            return 0m;
        }

        public decimal CalculateTotalAmount(decimal serviceAmount)
        {
            return serviceAmount
                + CalculateShippingFee(serviceAmount);
        }

        public bool IsFreeShipping(decimal serviceAmount)
        {
            return CalculateShippingFee(serviceAmount) == 0m;
        }
    }
}
