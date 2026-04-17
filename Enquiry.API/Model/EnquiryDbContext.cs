using Microsoft.EntityFrameworkCore;

using System.ComponentModel.DataAnnotations;

using System.ComponentModel.DataAnnotations.Schema;

namespace Enquiry.API.Model
{

    public class EnquiryDbContext : Microsoft.EntityFrameworkCore.DbContext
    {

        public EnquiryDbContext(DbContextOptions<EnquiryDbContext> options) : base(options)
        {

        }

    }

}