using AutoMapper;
using ServiceAPI.Model;
using ServiceAPI.Model.Dto_s;

namespace ServiceAPI.CommonResources
{
    public class MappingConfig
    {
        public static MapperConfiguration RegisterMaps()
        {
            var mapconfig = new MapperConfiguration(config=>
            {
                config.CreateMap<CouponDto,Coupons>();
                config.CreateMap<Coupons, CouponDto>();
            });
            return mapconfig;
        }
    }
}
