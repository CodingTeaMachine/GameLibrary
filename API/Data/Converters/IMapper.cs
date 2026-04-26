namespace API.Data.Converters;

public interface IMapper<in TIn, out TOut>
{
	TOut Map(TIn input);
}