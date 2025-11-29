public  class Katas
{
  public int  Solution(int value)
  {


    if (value <= 0) return 0;
    int finalSUm = Enumerable.Range(0, value)
    .Where(num => num % 3 == 0 || num % 5 == 0 )
    .Sum();

    return finalSUm;
  }
}