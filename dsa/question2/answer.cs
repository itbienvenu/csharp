

public class Kata1
{
  public static int[] ArrayDiff(int[] a, int[] b)
  {
    List<int> those = new List<int>();

    foreach(int x in a)
        {
            bool found = false;
            foreach(int y in b )
            {
                if ( x == y)
                {
                    found = true;
                    break;
                }
            }
            if (!found)
            {
                those.Add(x);
            }
        }
    return those.ToArray();
  }
}