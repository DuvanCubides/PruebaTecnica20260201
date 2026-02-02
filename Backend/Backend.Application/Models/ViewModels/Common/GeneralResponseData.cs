using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Models.ViewModels.Common
{
    public class GeneralResponseData<T> : GeneralResponse where T : class
    {
        public T? Data { get; set; }
        public GeneralResponseData(int code, string message, T? data) : base(code, message)
        {
            Data = data;
        }
    }
}


