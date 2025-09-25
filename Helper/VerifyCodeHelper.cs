using BLayer.Infrastructure;
using DLayer.Entities;
using DLayer.Helper;
using DLayer.MailModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HELPER
{
  public   class VerifyCodeHelper
    {
        private  readonly IUnitOfWork _uow;
        public readonly ISmsSenderService _SMS;
        private readonly IMailService _mailService;

      
        
    }
}
