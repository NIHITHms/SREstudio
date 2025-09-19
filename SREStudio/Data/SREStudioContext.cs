using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SREStudio.Components.model;

namespace SREStudio.Data
{
    public class SREStudioContext : DbContext
    {
        public SREStudioContext (DbContextOptions<SREStudioContext> options)
            : base(options)
        {
        }

        public DbSet<SREStudio.Components.model.Rule> Rule { get; set; } = default!;
    }
}
