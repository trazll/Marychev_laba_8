// internal class Program
// {
//     static void Main(string[] args)
//     {
//         Calculate(5);
//     }
//     static void Calculate(int t)
//     {
//         object x = 6;
//         int y = 7;
//         int z = y + t;
//     }
// }
static void Main(string[] args)
{
    State state1 = new State();
    Country country1 = new Country();
}
struct State
{
    public int x; public int y; public Country country; public State()
    {
        x = 0; y = 0; country = new Country();
    }
}
class Country
{
    public int x; public int y;
}