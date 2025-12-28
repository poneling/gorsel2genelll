using Catalog.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Catalog.Services
{
    public class BaseService
    {

        private static BaseService _instance;
        public static BaseService Instance
        {
            get
            {
                if (_instance is null)
                {
                    _instance = new BaseService();
                }
                return _instance;
            }
        }

        private CatalogContext context;
        public BaseService() { 
            context = new CatalogContext();
        }

        public E GetEntity<E>(object key) where E : class 
        {
            var set = context.Set<E>();
            var entity = set.Find(key);
            return entity;
        
        }

        public void AddEntity<E>(E varlik) where E:class
        { 
            var set= context.Set<E>();
            set.Add(varlik);
            context.SaveChanges();        
        }
        public void UpdateEntity<E>(E varlik) where E : class 
        {
            var set = context.Set<E>();
            set.Update(varlik);
            context.SaveChanges();
            
        }
        public List<T>GetAllEntities<T>(params string[ ] navigations) where T : class
        {
            IQueryable<T> set = context.Set<T>();
            if (navigations != null)
            {
                foreach (var n in navigations)
                {
                    set =set.Include(n);
                }
            }




            return set.ToList();

        }









    }
}
