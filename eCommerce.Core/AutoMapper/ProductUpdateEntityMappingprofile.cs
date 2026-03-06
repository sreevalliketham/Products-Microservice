using AutoMapper;
using eCommerce.Core.DTOs;
using eCommerce.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Core.AutoMapper
{
    internal class ProductUpdateEntityMappingprofile : Profile
    {
        public ProductUpdateEntityMappingprofile()
        {
            CreateMap<ProductUpdateRequest, Products>()
              .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.ProductName))
              .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category))
              .ForMember(dest => dest.UnitPrice, opt => opt.MapFrom(src => src.UnitPrice))
              .ForMember(dest => dest.QuantityInStock, opt => opt.MapFrom(src => src.QuantityInStock))
              .ForMember(dest => dest.ProductID, opt => opt.MapFrom(src => src.ProductID))
              ;
        }
    }
}
