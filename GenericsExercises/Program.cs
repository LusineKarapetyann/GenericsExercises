using static System.Runtime.InteropServices.JavaScript.JSType;

class Program
{
    static void Main()
    {
        //1
        var pair = new Pair<int, string>(7, "seven");
        var swapped = pair.SwapSides();
        Console.WriteLine($"{pair}, swapped {swapped}"); 

        //2
        int[] source = { 1, 2, 3, 4, 5 };
        int[] filtered = FilterAndProject.Filter(source, n => n % 2 == 0);
        string[] result = FilterAndProject.Project(filtered, n => $"N{n}");

        foreach (int item in source)
            Console.Write(item + " ");

        Console.WriteLine();

        foreach (int item in filtered)
            Console.Write(item + " ");

        Console.WriteLine();

        foreach (string item in result)
            Console.Write(item + " ");

        Console.WriteLine();

        //3
        Component c = ObjectCreation.Create<Component>();

        Console.WriteLine($"{c != null}");
        Console.WriteLine($"{c?.IsInitialized}");

        //4
        int n = 3;
        TopNBufferBuffer<int> buffer = new TopNBufferBuffer<int>(n);
        Random rand = new Random();

        for(int i = 0; i < 10; i++)
        {
            int randomNumber = rand.Next(1, 100);
            buffer.Add(randomNumber);
        }
        int[] top = buffer.GetBuffer();

        for(int i = 0; i < top.Length; i++)
            Console.Write(top[i] +  " ");

        Console.WriteLine();

        //5
        int number = 0;

        Func<int> countToThree = () =>
        {
            number++; 

            if (number < 3)
                throw new Exception();

            return number; 
        };

        Func<Exception, bool> shouldRetry = (Exception e) => true;

        Result<int> res = RetryExecutor.Execute(countToThree, 5, shouldRetry);

        Console.WriteLine($"Success: {res.Success}");   
        Console.WriteLine($"Attempts: {res.Attempts}"); 
        Console.WriteLine($"Value: {res.Value}");
    }
}

//1
public class Pair<T1, T2>
{
    public T1 Left { get; }
    public T2 Right { get; }

    public Pair(T1 l,T2 r)
    {
        Left = l;
        Right= r;
    }
    public Pair<T2,T1> SwapSides()
    {
        return new Pair<T2, T1> (Right, Left);
    }

    public override string ToString() => $"({Left}, {Right})";
}

//2
public static class FilterAndProject
{
    public static T[] Filter<T>(T[] items, Predicate<T> predicate)
    {
        if (items.Length == 0)
            throw new InvalidOperationException();
        
        T[] temp = new T[items.Length];
        int count = 0;

        foreach (T n in items)
        {
            if (predicate(n))
                temp[count++] = n;
        }

        T[] result = new T[count];
        Array.Copy(temp, result, count);

        return result;
    }

    public static TOut[] Project<TIn, TOut>(TIn[] filtered,Func<TIn,TOut> transform)
    {
        TOut[] result = new TOut[filtered.Length];

        for (int i = 0; i < filtered.Length; i++)
            result[i] = transform(filtered[i]);

        return result;
    }
}
 //3
public interface IInitializable
{
    bool IsInitialized { get; }
    void Initialize();
}

public class Component : IInitializable
{
    public bool IsInitialized { get; private set; } = false;

    public void Initialize()
    {
        IsInitialized = true; 
    }
}

public static class ObjectCreation
{
    public static T Create<T>() where T : IInitializable, new()
    {
        T obj = new();
        obj.Initialize();
        return obj;
    }
}

//4
public class TopNBufferBuffer<T>
{
    private readonly T[] buffer;
    public IComparer<T> comparer;
    private int count;

    public TopNBufferBuffer(int n)
    {
        if (n <= 0)
            throw new ArgumentException("Buffer size must be greater than 0");

        buffer = new T[n];
        comparer = comparer ?? Comparer<T>.Default;
        count = 0;
    }
    public void Add(T item)
    {
        int i;

        for(i = 0; i< count; i++)
        {
            if (comparer.Compare(item, buffer[i]) > 0)
                break;
        }

        if(i < buffer.Length)
        {
            int shift = Math.Min(count, buffer.Length - 1);
            for(int j = shift; j > i; j--)
                buffer[j] = buffer[j - 1];
            
            buffer[i] = item;
            if (count < buffer.Length)
                count++;
        }
    }

    public T[] GetBuffer()
    {
        T[] b = new T[count];
        Array.Copy(buffer, b, count);
        return b;
    }
}

//5
public class Result<T>
{
    public bool Success { get; set; }
    public T? Value { get; set; }
    public Exception? Error { get; set; }
    public int Attempts { get; set; }
}

public static class RetryExecutor
{
    public static Result<T> Execute<T>(Func<T> operation, int maxAttempts, Func<Exception, bool>? shouldRetry = null)
    {
        if (maxAttempts <= 0)
            throw new ArgumentException();

        Exception? last = null;

        for (int i = 1; i <= maxAttempts; i++)
        {
            try
            {
                return new Result<T>
                {
                    Value = operation(),
                    Success = true,
                    Attempts = i,
                    Error = null,
                };
            }
            catch (Exception ex)
            {
                last = ex;

                if (i == maxAttempts || (shouldRetry != null && !shouldRetry(ex)))
                {
                    return new Result<T>
                    {
                        Success = false,
                        Attempts = i,
                        Error = last,
                    };
                }
            }
        }
        return new Result<T> { Success = false, Error = last, Attempts = maxAttempts };
    }
}