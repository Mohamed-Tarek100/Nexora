using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Application.Common.Interfaces
{
    public interface IEmailBodyBuilder
    {
        public string GenerateEmailBody(string Templete,Dictionary<string,string> TempleteModel);
    }
}
