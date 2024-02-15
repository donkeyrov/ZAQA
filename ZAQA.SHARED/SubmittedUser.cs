using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZAQA.SHARED
{
    [NotMapped]
    [Index("USerID", "FeedbackRequestID", IsUnique = true, Name = "IDX_USER_REQUEST")]
    public class SubmittedUser
    {
        public int USerID;
        public string Firstname;
        public string Surname;
        public string POsition;
        public int FeedbackRequestID;
    }
}
