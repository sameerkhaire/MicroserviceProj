using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServiceAPI.CommonResources;
using ServiceAPI.Data;
using ServiceAPI.Model;
using ServiceAPI.Model.Dto_s;

namespace ServiceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CouponController : ControllerBase
    {
        private AppDbContext _context;
        private ResponseDto _respo;
        private IMapper _mapper;
        public CouponController(AppDbContext context,IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
            _respo = new ResponseDto();
        }

        [HttpGet]
        public ActionResult<ResponseDto> GetAll()
        {
            try
            {
                var data = _context.coupons.ToList();
                _respo.Result = _mapper.Map<IEnumerable<CouponDto>>(data);
                return Ok(_respo);
            }
            catch (Exception ex)
            {
                _respo.Result = new ResponseDto();
                _respo.IsSuccess = false;
                _respo.Message = ex.Message;
                return _respo;
            }
        }
        [HttpGet("{id:int}")]
        public ResponseDto GetbyId(int id)
        {
            try
            {
                var data = _context.coupons.FirstOrDefault(x => x.CouponId == id);
                _respo.Result = _mapper.Map<CouponDto>(data);
                return _respo;
            }
            catch(Exception ex)
            {
                _respo.Result = new ResponseDto();
                _respo.IsSuccess = false;
                _respo.Message = ex.Message;
                return _respo;
            }
        }
        [HttpGet("GetByCoupon/{couponcode}")]
        public ResponseDto GetByCoupon(string couponcode)
        {
            try
            {
                var data = _context.coupons.FirstOrDefault(x => x.CouponCode.ToLower() == couponcode.ToLower());
                _respo.Result = _mapper.Map<CouponDto>(data);
                return _respo;
            }
            catch (Exception ex)
            {
                _respo.Result = new ResponseDto();
                _respo.IsSuccess = false;
                _respo.Message = ex.Message;
                return _respo;
            }
        }
        [HttpPost]
        public ResponseDto PostCoupon([FromBody] CouponDto coupon)
        {
            try
            {
                Coupons data = _mapper.Map<Coupons>(coupon);
                _context.coupons.Add(data);
                _context.SaveChanges();
                _respo.Result = _mapper.Map<CouponDto>(data);
                return _respo;
            }
            catch (Exception ex)
            {
                _respo.Result = new ResponseDto();
                _respo.IsSuccess = false;
                _respo.Message = ex.Message;
                return _respo;
            }
        }
        [HttpPut]
        public ResponseDto UpdateCoupon([FromBody] CouponDto coupon)
        {
            try
            {
                Coupons data = _mapper.Map<Coupons>(coupon);
                _context.coupons.Update(data);
                _context.SaveChanges();
                _respo.Result = _mapper.Map<CouponDto>(data);
                return _respo;
            }
            catch (Exception ex)
            {
                _respo.Result = new ResponseDto();
                _respo.IsSuccess = false;
                _respo.Message = ex.Message;
                return _respo;
            }
        }
        [HttpDelete]
        public ResponseDto DeleteCoupon(int id)
        {
            try
            {
                Coupons data = _context.coupons.FirstOrDefault(x=>x.CouponId==id);
                _context.coupons.Remove(data);
                _context.SaveChanges();
                _respo.Result = _mapper.Map<CouponDto>(data);
                return _respo;
            }
            catch (Exception ex)
            {
                _respo.Result = new ResponseDto();
                _respo.IsSuccess = false;
                _respo.Message = ex.Message;
                return _respo;
            }
        }
    }
}
