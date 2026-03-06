using AutoMapper;
using eCommerce.Core.DTOs;
using eCommerce.Core.Entities;
using Microsoft.AspNetCore.Identity.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Core.AutoMapper
{
    public class ProductAddRequestMappingProfile : Profile
    {
        public ProductAddRequestMappingProfile()
        {
            CreateMap<ProductAddRequest, Products>()
              .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.ProductName))
              .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category))
              .ForMember(dest => dest.UnitPrice, opt => opt.MapFrom(src => src.UnitPrice))
              .ForMember(dest => dest.QuantityInStock, opt => opt.MapFrom(src => src.QuantityInStock))
              ;
        }
    }

}
