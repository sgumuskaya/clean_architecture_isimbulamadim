namespace Core.BaseEntities;

public abstract class ObjectConverter<T, TIn> where T : ObjectConverter<T, TIn>, new()
{
    public abstract T CopyFields(TIn obj);

    public static T FromObject(TIn obj)
    {
        return new T().CopyFields(obj);
    }

    public static IEnumerable<T> FromObject(IEnumerable<TIn> obj)
    {
        return obj?.Select(FromObject);
    }

    public static PagedResponse<T> FromObject(PagedResponse<TIn> obj)
    {
        return new(obj.Page, obj.PageSize, obj.TotalCount, FromObject(obj.Data));
    }
}