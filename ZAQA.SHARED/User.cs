using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZAQA.SHARED
{
    [Index(nameof(Username), IsUnique = true)]
    [Index(nameof(ManNumber), IsUnique = true)]
    [Index(nameof(Email), IsUnique = true)]
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserId { get; set; }
        [Required]
        [MinLength(5)]
        [MaxLength(20)]
        public string Username { get; set; }
        [Required]
        [MinLength(6)]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Required]
        public string ManNumber { get; set; }
        [Required]
        public string Firstname { get; set; }
        [Required]
        public string Surname { get; set; }
        public string? Othername { get; set; }
        [RegularExpression("[0-9]{6}[/][0-9]{2}[/][0-9]{1}", ErrorMessage = "NRC Must Match ######/##/#")]
        public string Nrc { get; set; }
        [Required]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
        [DataType(DataType.PhoneNumber)]
        public string? Phone { get; set; }

        public string? Address { get; set; }
        [Required]
        public int BranchId { get; set; }
        
        public int? DepartmentId { get; set; }
        
        public int? SectionId { get; set; }
        
        public int? EmployeeTypeId { get; set; }
        public int JobTitleId { get; set; }
        public int JobGradeId { get; set; }
        public int GenderId { get; set; }
        public int TownId { get; set; }
        [Required]
        public int PositionId { get; set; }
  
        public int? SupervisorId { get; set; }

        [DefaultValue(false)]
        public bool UseAD { get; set; }
        [DefaultValue(true)]
        public bool Active { get; set; }
        [DefaultValue(false)]
        public bool IsSupervisor { get; set; }
        [DataType(DataType.Date)]
        public DateTime StartWorkDate { get; set; }
        [DataType(DataType.Date)]
        public DateTime EndWorkDate { get; set; }
        public DateTime DateCreated { get; set; }
        public string CreatedBy { get; set; }

        public EmployeeType EmployeeType { get; set; }                  
        public Branch Branch { get; set; }                  
        public Department Department { get; set; }                  
        public Section Section { get; set; }                  
        public Position Position { get; set; }                  

    }
}
