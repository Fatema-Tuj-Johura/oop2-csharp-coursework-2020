using System;

namespace ParamsApplication1
{
    class Geeks
    {
        // function using object type params  
        public void result(params object[] array)
        {
            for (int i = 0; i < array.Length; i++)
            {

                // Display result 
                Console.WriteLine(array[i]);
            }
        }
        static void Main(string[] args)
        {
            Geeks gfg = new Geeks();

            // Variable length arguments 
            gfg.result("Geeks", "GFG",
                       "ProGeek Cup 2.0",
                            "G4G", "100");
        }
    }
}
