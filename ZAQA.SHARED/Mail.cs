using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZAQA.SHARED
{
    public class Mail
    {
        public int MailId { get; set; }
        public string SendEmailAddress { get; set; }
        public string ReceiverEmailAddress { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        public bool Read { get; set; }
        public bool Replied { get; set; }
        public bool Deleted { get; set; }
        public bool Forwarded { get; set; }
        public string CreatedBy { get; set; }
        public DateTime DateCreated { get; set; }
    }
}
