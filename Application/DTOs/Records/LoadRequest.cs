using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Records
{
    public class LoadRequest
    {
        public int Skip { get; set; }
        public int Take { get; set; }
        public string? SortField { get; set; }
        public bool Descending { get; set; }
    }

}
