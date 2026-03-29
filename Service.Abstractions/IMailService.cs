using Contract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Abstractions
{
    public interface IMailService
    {
        Task SendEmailAsync(MailDto mail);
    }
}
