using Microsoft.EntityFrameworkCore;
using NZWalks.API.Models.Domain;

namespace NZWalks.API.Data
{
    public class NZWalksDbContext : DbContext
    {
        public NZWalksDbContext(DbContextOptions<NZWalksDbContext> dbContextOptions) : base(dbContextOptions) { }

        public DbSet<Difficulty> Difficulties { get; set; }
        public DbSet<Region> Regions { get; set; }
        public DbSet<Walk> Walks { get; set; }
        public DbSet<Image> Images { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            var difficulties = new List<Difficulty>
            {
                new Difficulty
                {
                    Id = Guid.Parse("055eae0a-2797-4ebf-b6ec-53ed8c19be50"),
                    Name = "Easy"
                },
                new Difficulty
                {
                    Id = Guid.Parse("1aa88843-2157-4025-8047-9a48151deef7"),
                    Name = "Medium"
                },
                new Difficulty
                {
                    Id = Guid.Parse("1b1a7b3f-d2fc-40f8-b0c7-a0d8d5347fe0"),
                    Name = "Hard"
                }
            };
            modelBuilder.Entity<Difficulty>().HasData(difficulties);

            var regions = new List<Region>
            {
                new Region
                {
                    Id = Guid.Parse("002124ab-29a2-42c2-9f1d-7eb0bd609ee7"),
                    Code = "AKL",
                    Name = "Auckland",
                    RegionImageUrl = "AKL.jpg"
                },
                new Region
                {
                    Id = Guid.Parse("030eae1d-82f4-4b96-8978-4783db684724"),
                    Code = "BOP",
                    Name = "Bay of planty",
                    RegionImageUrl = "BOP.jpg"
                },
                new Region
                {
                    Id = Guid.Parse("a90cde2f-e45b-4f99-ae3f-0f1de8cf3c4a"),
                    Code = "WGN",
                    Name = "Wellington",
                    RegionImageUrl = "WGN.jpg"
                },
                new Region
                {
                    Id = Guid.Parse("61138283-704a-4e29-9804-c6ac3ad28d0c"),
                    Code = "NSN",
                    Name = "Nelson",
                    RegionImageUrl = "NSN.jpg"
                },
                new Region
                {
                    Id = Guid.Parse("966a9eed-582f-448d-be1f-e336a8105655"),
                    Code = "STL",
                    Name = "SouthLand",
                    RegionImageUrl = "STL.jpg"
                }
            };
            modelBuilder.Entity<Region>().HasData(regions);
        }
    }
}
