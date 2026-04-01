using System.Collections.Generic;

namespace DataCloak.Abstractions;

public interface ITransformStrategy<T>
{
    T Transform(T input);
}