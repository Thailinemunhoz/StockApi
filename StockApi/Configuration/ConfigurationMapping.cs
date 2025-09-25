using StockApi.Application.Dtos.Request;
using StockApi.Application.Dtos.Response;
using StockApi.Domain.Entities;
using AutoMapper;

public class ConfigurationMapping : Profile
{
    public ConfigurationMapping()
    {
        CreateMap<Product, ProductResponseDto>();
        CreateMap<ProductRequestDto, Product>();

        CreateMap<Vehicle, VehicleResponseDto>();
        CreateMap<VehicleRequestDto, Vehicle>();
    }
}