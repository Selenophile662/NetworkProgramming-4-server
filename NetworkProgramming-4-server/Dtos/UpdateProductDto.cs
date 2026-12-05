using System;
using System.Collections.Generic;
using System.Text;

namespace NetworkProgramming_4_server.Dtos
{
    public class UpdateProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
    }
}
