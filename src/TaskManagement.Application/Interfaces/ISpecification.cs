namespace TaskManagement.Application.Interfaces;

public interface ISpecification<T> {
    System.Linq.Expressions.Expression<Func<T, bool>>? Criteria {
        get;
    }
    Func<IQueryable<T>, IOrderedQueryable<T>>? OrderBy {
        get;
    }
}
