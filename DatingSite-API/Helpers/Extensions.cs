using System;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;

namespace DatingSite_API.Helpers
{
    public static class Extensions
    {
        public static int CalculateAge(this DateTime dateTime)
        {
            var age = DateTime.Today.Year - dateTime.Year;
            if (dateTime.AddYears(age) > DateTime.Today)
                age--;
            return age;
        }


        public static void AddApplicationError(this HttpResponse response, string message)
        {
            response.Headers["Application-Error"] = message;
            response.Headers["Access-Control-Expose-Headers"] = "Application-Error";
            response.Headers["Access-Control-Allow-Origin"] = "*";
        }

        public static void AddPagination(this HttpResponse response, int currentPage, int pageSize, int totalItems, int totalPages)
        {
            var paginationHeader = new PaginationHeader(currentPage,pageSize,totalItems,totalPages);
            response.Headers["Pagination"] = JsonConvert.SerializeObject(paginationHeader);
            response.Headers["Access-Control-Expose-Headers"] = "Pagination";
        }
    }
}