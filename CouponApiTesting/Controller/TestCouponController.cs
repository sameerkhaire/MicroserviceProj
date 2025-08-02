using FakeItEasy;
using ServiceAPI.CommonResources;
using ServiceAPI.Controllers;
using ServiceAPI.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CouponApiTesting.Controller
{
    public class TestCouponController
    {
        private readonly CouponController _couponController;
        public TestCouponController()
        {
            this._couponController=A.Fake<CouponController>();
        }
        private static ResponseDto CreateFakeCoupon()=> A.Fake<ResponseDto>();
    }
}
