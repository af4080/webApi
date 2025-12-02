using hmWevAPI.Data;
using hmWevAPI.DTO;
using hmWevAPI.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using static hmWevAPI.DTO.ProudctsDto;

namespace hmWevAPI.Repositories
{
    public class ProudctRepository : IProudctRepository
    {
        //BigByteContext context = ContextFactory.CreateContext();
        private readonly BigByteContext _context;
        public ProudctRepository(BigByteContext context)
        {
            _context = context;
        }



        #region  crud
        //getwith category
        //dto
        public List<ProudctCategoryDto> GetProudctCategoryDtoWithCategory()
        {
            var prod = _context.Proudct.Where(p => !p.IsDeleted).Select((p => new ProudctCategoryDto
            { Description = p.Description, Name = p.Name, Price = p.Price, Picture = p.Picture, Category = p.category.Name })).ToList();
            return prod;
        }
        //dto
        public ProudctCategoryDto? GetProudctById(int id)
        {
            var prod = _context.Proudct.Where(p => p.Id == id && p.IsDeleted == false).Select((p => new ProudctCategoryDto
            { Description = p.Description, Name = p.Name, Price = p.Price, Picture = p.Picture, Category = p.category.Name })).ToList();
            if (prod.Count > 0)
            {
                return prod[0];
            }
            else
                return null;


        }

        //delete
        public bool delProd(int id)
        {
            var a = _context.Proudct.FirstOrDefault(p => p.Id == id);
            if (a != null)
            {
                a.IsDeleted = true;
                _context.SaveChanges();
                return true;
            }
            return false;
        }



        //post
        //proc
        public int CreateProudctsWithProc(CreateProdDto proudcts)
        {
            var outputParm = new SqlParameter
            {
                ParameterName = "@lastId",
                SqlDbType = System.Data.SqlDbType.Int,
                Direction = System.Data.ParameterDirection.Output
            };
            var parmeters = new[]
            {
                new SqlParameter("@Name" ,proudcts.Name),
                new SqlParameter("@Description",proudcts.Description),
                new SqlParameter("@Price",proudcts.Price),
                new SqlParameter("@Picture",proudcts.Picture),
                new SqlParameter("@CategoryId",proudcts.CategoryId),
                new SqlParameter("@IsDeleted",false),
                outputParm
            };
            _context.Database.ExecuteSqlRaw(
                "EXEC CreateProducts_Proc @Name,@Description,@Price,@Picture,@CategoryId,@IsDeleted,@lastId OUTPUT",
                parmeters
                );
            int lastid = (int)outputParm.Value;
            return lastid;

        }

        #endregion


        #region extra 
        //get
        public List<Proudct> GetProuduct(string id)
        {
            var proudctTags = _context.Proudct
                 .Include(x => x.category)
                 .Where(p => p.category.Id == int.Parse(id) && !p.IsDeleted).ToList();


            return proudctTags;
        }

        public List<Proudct> GetProudctByName()
        {
            return _context.Proudct.Include(p => p.category.Kind).OrderBy(c => c.Name).Where(p => !p.IsDeleted).ToList();

        }

        //dto
        public List<ReadProudctDto> GetReadProudctDtoByName()
        {
            var prod = _context.Proudct.Include(p => p.category.Kind).OrderBy(c => c.Name).Where(p => !p.IsDeleted).Select((p => new ReadProudctDto
            { Description = p.Description, Name = p.Name, Price = p.Price, Picture = p.Picture })
                ).ToList();
            return prod;

        }
        public List<Proudct> GetProuductWithCategory()
        {
            return _context.Proudct.Include(p => p.category.Kind).Where(p => !p.IsDeleted).ToList();
        }
        //post
        //dto
        public void CreateProdDto(List<CreateProdDto> proudcts)
        {
            List<Proudct> newProudcts = new List<Proudct>();
            for (int i = 0; i < proudcts.Count; i++)
            {
                newProudcts.Add(new Proudct
                {
                    Name = proudcts[i].Name,
                    Price = proudcts[i].Price,
                    Description = proudcts[i].Description,
                    category = _context.Category.FirstOrDefault(p => p.Id == proudcts[i].CategoryId)
                });

            }

            _context.Proudct.AddRange(newProudcts);
            _context.SaveChanges();
        }
        //post
        public void createProds(List<Proudct> proudcts)
        {
            _context.Proudct.AddRange(proudcts);
            _context.SaveChanges();
        }
        //get
        public List<ReadProudctDto> GetProuductdto()
        {
            var prod = _context.Proudct.Where(p => !p.IsDeleted).Select(p => new ReadProudctDto
            { Description = p.Description, Name = p.Name, Price = p.Price, Picture = p.Picture }).ToList();
            return prod;
        }
        //post
        //tran
        public bool CreateProudcts(List<CreateProdDto> proudcts)
        {
            using var transaction = _context.Database.BeginTransaction();

            try
            {
                foreach (var item in proudcts)
                {


                    var outputParm = new SqlParameter
                    {
                        ParameterName = "@lastId",
                        SqlDbType = System.Data.SqlDbType.Int,
                        Direction = System.Data.ParameterDirection.Output
                    };
                    var parmeters = new[]
                    {
                        new SqlParameter("@Name" ,item.Name),
                        new SqlParameter("@Description",item.Description),
                        new SqlParameter("@Price",item.Price),
                        new SqlParameter("@Picture",item.Picture),
                        new SqlParameter("@CategoryId",item.CategoryId),
                        new SqlParameter("@IsDeleted",false),
                outputParm
            };
                    _context.Database.ExecuteSqlRaw(
                        "EXEC CreateProudcts_proc @Name,@Description,@Price,@Picture,@CategoryId,@IsDeleted,@lastId OUTPUT",
                        parmeters
                        );
                    int lastid = (int)outputParm.Value;

                }
                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                return false;
            }
        }
        #endregion
















    }
}