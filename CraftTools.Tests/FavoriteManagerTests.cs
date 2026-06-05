using System;
using System.Collections.Generic;
using Xunit;
using CraftTools.Core;

namespace CraftTools.Tests
{
    public class FavoriteManagerTests
    {
        [Fact]
        public void AddToFavorites_ValidResource_AddsSuccessfully()
        {
            var manager = new FavoriteManager();
            var res = new Resource { Id = 1, Title = "Figma", Category = "Design" };
            manager.AddToFavorites(res);
            Assert.Equal(1, manager.GetFavoritesCount()); // EP (Позитивний)
        }

        [Fact]
        public void AddToFavorites_NullResource_ThrowsException()
        {
            var manager = new FavoriteManager();
            Assert.Throws<ArgumentNullException>(() => manager.AddToFavorites(null)); // EP (Негативний)
        }

        [Fact]
        public void AddToFavorites_ExceedLimit_ThrowsException()
        {
            var manager = new FavoriteManager { MaxCapacity = 2 };
            manager.AddToFavorites(new Resource { Id = 1 });
            manager.AddToFavorites(new Resource { Id = 2 });
            var res3 = new Resource { Id = 3 };
            Assert.Throws<InvalidOperationException>(() => manager.AddToFavorites(res3)); // BVA (Граничне + 1)
        }
        [Fact]
        public void AddToFavorites_DuplicateId_ThrowsException()
        {
            // Arrange
            var manager = new FavoriteManager();
            manager.AddToFavorites(new Resource { Id = 1, Title = "A" });
            var resDuplicate = new Resource { Id = 1, Title = "B" };

            // Act & Assert
            Assert.Throws<ArgumentException>(() => manager.AddToFavorites(resDuplicate)); 
        }
        [Fact]
        public void FilterByCategory_ExistingCategory_ReturnsList()
        {
            var manager = new FavoriteManager();
            manager.AddToFavorites(new Resource { Id = 1, Category = "Design" });
            manager.AddToFavorites(new Resource { Id = 2, Category = "Dev" });

            var result = manager.FilterByCategory("Design");

            Assert.Single(result); 
        }

        [Fact]
        public void FilterByCategory_NonExistingCategory_ReturnsEmpty()
        {
            var manager = new FavoriteManager();
            manager.AddToFavorites(new Resource { Id = 1, Category = "Design" });

            var result = manager.FilterByCategory("SEO");
            Assert.Empty(result); 
        }
        [Fact]
        public void FilterByCategory_EmptyCategory_ThrowsException()
        {
            var manager = new FavoriteManager();
            Assert.Throws<ArgumentException>(() => manager.FilterByCategory("")); 
        }
        [Fact]
        public void UpdateRating_ValidScore3_UpdatesSuccessfully()
        {
            var manager = new FavoriteManager();
            var res = new Resource { Id = 1 };
            manager.AddToFavorites(res);
            manager.UpdateRating(res, 3);
            Assert.Equal(3, res.Rating); 
        }
        [Fact]
        public void UpdateRating_Score1_UpdatesSuccessfully()
        {
            var manager = new FavoriteManager();
            var res = new Resource { Id = 1 };
            manager.AddToFavorites(res);
            manager.UpdateRating(res, 1);
            Assert.Equal(1, res.Rating); 
        }
        [Fact]
        public void UpdateRating_Score5_UpdatesSuccessfully()
        {
            var manager = new FavoriteManager();
            var res = new Resource { Id = 1 };
            manager.AddToFavorites(res);
            manager.UpdateRating(res, 5);
            Assert.Equal(5, res.Rating); 
        }
        [Fact]
        public void UpdateRating_Score0_ThrowsException()
        {
            var manager = new FavoriteManager();
            var res = new Resource { Id = 1 };
            manager.AddToFavorites(res);

            Assert.Throws<ArgumentOutOfRangeException>(() => manager.UpdateRating(res, 0));
        }
        [Fact]
        public void UpdateRating_Score6_ThrowsException()
        {
            var manager = new FavoriteManager();
            var res = new Resource { Id = 1 };
            manager.AddToFavorites(res);

            Assert.Throws<ArgumentOutOfRangeException>(() => manager.UpdateRating(res, 6)); // BVA (Верхня границя + 1)
        }
    }
}