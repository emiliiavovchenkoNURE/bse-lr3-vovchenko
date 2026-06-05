using System;
using System.Collections.Generic;
using System.Linq;

namespace CraftTools.Core
{
    public class Resource
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Category { get; set; }
        public int Rating { get; set; }
    }

    public class FavoriteManager
    {
        private List<Resource> _favorites = new List<Resource>();
        public int MaxCapacity { get; set; } = 5;

        // Метод 1
        public void AddToFavorites(Resource res)
        {
            if (res == null) 
                throw new ArgumentNullException(nameof(res));
            
            if (_favorites.Count >= MaxCapacity) 
                throw new InvalidOperationException("Limit reached");
            
            if (_favorites.Any(r => r.Id == res.Id)) 
                throw new ArgumentException("Already exists");
            
            _favorites.Add(res);
        }

        // Метод 2
        public List<Resource> FilterByCategory(string category)
        {
            if (string.IsNullOrWhiteSpace(category)) 
                throw new ArgumentException("Category cannot be empty");
            
            return _favorites.Where(r => r.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        // Метод 3
        public void UpdateRating(Resource res, int score)
        {
            if (score < 1 || score > 5) 
                throw new ArgumentOutOfRangeException("Score must be 1-5");
            
            var existing = _favorites.FirstOrDefault(r => r.Id == res.Id);
            if (existing == null) 
                throw new KeyNotFoundException("Resource not in favorites");
            
            existing.Rating = score;
        }
        
        public int GetFavoritesCount() => _favorites.Count;
    }
}