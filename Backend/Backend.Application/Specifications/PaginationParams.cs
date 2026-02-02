using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Specifications
{
    public class PaginationParams
    {
        public int PageIndex { get; set; } = 1;
        private const int MaxPageSize = 100;
        private int _PageSize = 10;
        public bool Pagination { get; set; } = true;
        public int PageSize
        {
            get => _PageSize;
            set => _PageSize = (value > MaxPageSize) ? MaxPageSize : value;
        }
        public PaginationParams(int? pageIndex, int? pageSize)
        {
            PageIndex = pageIndex is null ? 1 : pageIndex.Value;
            PageSize = pageSize is null ? _PageSize : pageSize.Value;
        }
        public PaginationParams() { }
    }
}
