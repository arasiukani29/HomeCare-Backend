using Microsoft.EntityFrameworkCore;

namespace HomeCare.Data
{
    public class HomeCareDBContext :DbContext
    {
          public HomeCareDBContext(DbContextOptions<HomeCareDBContext> options): base(options)
        {
            
        }

    
    }
}