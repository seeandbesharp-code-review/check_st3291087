using System;
using System.Collections.Generic;
using System.Text;

namespace DTO
{
    public record OrderReqDTO
    (
        DateTime OrderDate,

        double OrderSum,

        int UserId,
    ICollection<OrderItemDTO> OrderItems

    );
    public record OrderResDTO
   (
        int Id,
       DateTime OrderDate,

       double OrderSum,

       int UserId,
   ICollection<OrderItemDTO> OrderItems

   );
    public record OrderItemDTO(
            int ProductId,
            int Ouantity
            );
}
