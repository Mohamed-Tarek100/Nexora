using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Application.Common.Models
{
    public record EmailAttachment(string FileName, byte[] Content, string ContentType = "application/octet-stream");
   
}
