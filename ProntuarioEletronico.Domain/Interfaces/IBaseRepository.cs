using ProntuarioEletronico.Domain.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ProntuarioEletronico.Domain.Interfaces
{
    public interface IBaseRepository <TEntity> where TEntity : BaseEntity
    {
        void Insert(TEntity entity);
        void Update(TEntity entity);
        void Delete(int Id);
        IList<TEntity> Select();
        TEntity Select(int Id);

        public IList<TEntity> GetFiltro<TEntity>(Expression<Func<TEntity, bool>> filter = null, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
            string includeProperties = null, int? take = null) where TEntity : class;
    }
}
