using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Models.ViewModels.Common
{
    public class GeneralResponse
    {
        public int Code { get; set; }
        public string Message { get; set; }
        public GeneralResponse(int code, string message)
        {
            Code = code;
            Message = message;
        }
    }
}
