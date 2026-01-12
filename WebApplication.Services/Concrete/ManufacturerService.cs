using System;
using System.Linq;
using System.Net.Sockets;
using System.Runtime.ExceptionServices;
using WebApplication.Services.Abstract;

namespace WebApplication.Services.Concrete
{
    public class ManufacturerService : IManufacturerService
    {
        private IDataProvider _dataProvider;

        public string GetManufacturerByModel(string model)
        {
            var result = _dataProvider.Models
                .Where(m => m.Id == model)
                .Select(m => new
                {
                    ManufacturerId = m.Manufacturer.Id,
                    ManufacturerName = m.Manufacturer.ManufacturerName
                })
                .FirstOrDefault();
            return result?.ManufacturerName??"";
        }
    }
}