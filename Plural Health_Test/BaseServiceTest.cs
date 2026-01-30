using Plural_Health_Project_.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plural_Health_Test
{
    public abstract class BaseServiceTest
    {

        protected ApplicationDbContext CreateDbContext()
        {
            return TestDbContextFactory.Create();
        }

    }
}
