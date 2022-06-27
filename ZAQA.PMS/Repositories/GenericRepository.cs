using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using ZAQA.PMS.Data;

namespace ZAQA.PMS.Repositories
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : class
    {
        /// <summary>
        /// 
        /// </summary>
        protected readonly ApplicationDbContext dbContext;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="db"></param>
        public GenericRepository(ApplicationDbContext db)
        {
            dbContext = db;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        public bool Add(TEntity entity)
        {
            try
            {
                dbContext.Set<TEntity>().Add(entity);
                dbContext.SaveChanges();
                return true;
            }
            catch 
            {
                return false;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="entities"></param>
        public bool AddRange(IEnumerable<TEntity> entities)
        {
            try
            {
                dbContext.Set<TEntity>().AddRange(entities);
                dbContext.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public IEnumerable<TEntity> Find(Expression<Func<TEntity, bool>> predicate)
        {
            return dbContext.Set<TEntity>().Where(predicate);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public TEntity Get(int id)
        {
            try
            {
                var entity = dbContext.Set<TEntity>().Find(id);
                return entity;
            }
            catch
            {
                return null;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerable<TEntity> GetAll()
        {
            return dbContext.Set<TEntity>().ToList();
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        public bool Remove(TEntity entity)
        {
            try
            {
                dbContext.Set<TEntity>().Remove(entity);
                dbContext.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="entities"></param>
        public bool RemoveRange(IEnumerable<TEntity> entities)
        {
            try
            {
                dbContext.Set<TEntity>().RemoveRange(entities);
                dbContext.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        public bool Update(TEntity entity)
        {
            try
            {
                dbContext.Set<TEntity>().Update(entity);
                dbContext.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entities"></param>
        public bool UpdateRange(IEnumerable<TEntity> entities)
        {
            try
            {
                dbContext.Set<TEntity>().UpdateRange(entities);
                dbContext.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
