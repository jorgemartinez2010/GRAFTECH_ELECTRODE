using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Management;
using GRAFTECH.Models;
using GRAFTECH.Services;

namespace GRAFTECH.Services
{
    public class OrderService
    {
        private readonly SqlService _sqlService;

        public OrderService(SqlService sqlService)
        {
            _sqlService = sqlService;
        }

        public Result<List<OrderSelect>> GetOrdersSelect()
        {
            var result = _sqlService.GetOrdersSelect();
            if (result.IsSuccess)
            {
                return Result<List<OrderSelect>>.Success(result.Data);
            }
            return Result<List<OrderSelect>>.Failure(result.Message);
        }
        public Result<OrderDetail> GetOrderDetails(int Order_ID)
        {
            var result = _sqlService.GetOrderDetails(Order_ID);
            if (result.IsSuccess)
            {
                return Result<OrderDetail>.Success(result.Data);
            }
            return Result<OrderDetail>.Failure(result.Message);
        }
        public Result<bool> RecalculatePallets(int Order_ID)
        {
            var result = _sqlService.RecalculatePallets(Order_ID);
            if (result.IsSuccess)
            {
                return Result<bool>.Success(result.Data);
            }
            return Result<bool>.Failure(result.Message);
        }
        public Result<bool> DeleteOrderDetail(int Order_Detail_ID)
        {
            var result = _sqlService.DeleteOrderDetail(Order_Detail_ID);
            if (result.IsSuccess)
            {
                return Result<bool>.Success(result.Data);
            }
            return Result<bool>.Failure(result.Message);
        }
    }
}