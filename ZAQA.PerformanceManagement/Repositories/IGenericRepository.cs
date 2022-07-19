using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using ZAQA.PerformanceManagement.Data;

namespace ZAQA.PerformanceManagement.Repositories
{
    /// <summary>
    /// Geneneric interface which all interfaces inherits from to implement the default methods
    /// </summary>
    /// <typeparam name="TEntity">Class name which the interface is bound to</typeparam>
    public interface IGenericRepository<TEntity> where TEntity : class
    {
        /// <summary>
        /// Gets an integer Id and finds a corresponding entity with the specified Id
        /// </summary>
        /// <param name="id">Id of an entity to find</param>
        /// <returns>Returns object of type class when found or null when not found</returns>
        TEntity Get(int id);
        /// <summary>
        /// Gets a list of all entities in collection
        /// </summary>
        /// <returns>Returns a list of all the entities in the collection</returns>
        IEnumerable<TEntity> GetAll();
        /// <summary>
        /// Gets a list of entities based on specified predicate
        /// </summary>
        /// <param name="predicate">predicate of search creteria used to select the entities</param>
        /// <returns>Returns a list of the entities selected from the collection</returns>
        IEnumerable<TEntity> Find(Expression<Func<TEntity, bool>> predicate);

        /// <summary>
        /// Adds an entity to the collection
        /// </summary>
        /// <param name="entity">Entity to be added to collection</param>
        bool Add(TEntity entity);
        /// <summary>
        /// Adds multiple entities to the collection
        /// </summary>
        /// <param name="entities">List of entities to be added</param>
        bool AddRange(IEnumerable<TEntity> entities);
        /// <summary>
        /// Updates a single entity
        /// </summary>
        /// <param name="entity">Entity to be updated</param>
        bool Update(TEntity entity);
        /// <summary>
        /// Updates multiple entities in a collection
        /// </summary>
        /// <param name="entities">List of entities to be updated</param>
        bool UpdateRange(IEnumerable<TEntity> entities);
        /// <summary>
        /// Deletes a single entity from a collection
        /// </summary>
        /// <param name="entity">Entity to be deleted</param>
        bool Remove(TEntity entity);
        /// <summary>
        /// Deletes multiple entities from a collection
        /// </summary>
        /// <param name="entities">List of entities to be deleted from collection</param>
        bool RemoveRange(IEnumerable<TEntity> entities);
    }
}
