using System;
using System.Linq.Expressions;

namespace Declaration.Application.Specifications
{
    public interface ISpecification<T>
    {
        Expression<Func<T, bool>> ToExpression();
    }
}
