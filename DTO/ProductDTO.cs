using System;
using System.Collections.Generic;
using System.Text;

namespace DTO
{
    public record ProductDTO
    (
        int id,
        string ProductName,

        string CategoryName,

        decimal Price,

        string Description,

        string ImageName
    );
}
