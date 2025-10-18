namespace Task19._10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int[] num = { -2, 8, -6, 4, 7, -9 };
            //int[] result = ConvertToPositive(num);
            //foreach (int i in result)
            //{
            //    Console.WriteLine(i);
            //}


            //int count=int.Parse(Console.ReadLine());
            //string word = Console.ReadLine();
            //Console.WriteLine(Repeat(word,count));




            //string str = Console.ReadLine();
            //Console.WriteLine(IsPalindrome(str));


            //string str = Console.ReadLine();
            //Console.WriteLine(RemoveRepetition(str));




            //string str= Console.ReadLine();
            //Console.WriteLine(ConvertToReversed(str));




            //string str = Console.ReadLine();
            //foreach (string s in DivideByGap(str))
            //{
            //    Console.WriteLine(s);
            //}




            //string str = Console.ReadLine();
            //Console.WriteLine(FirstFourLetters(str));


            //string str = Console.ReadLine();
            //Console.WriteLine(DomainPart(str));




            //string str = Console.ReadLine();
            //Console.WriteLine(IsAllAreSymbols(str));





            //string text = Console.ReadLine();
            //Console.WriteLine(CapitalizeLetter(text));




            //string[] fullNames = { "Sevgi Fərəcli", "Leyla Məmmədova", "Elvin Həsənov" };

            //string[] names = ExtractNames(fullNames);

            //foreach (string name in names)
            //{
            //    Console.WriteLine(name);
            //}







            //Account account = new Account();
            //string username = Console.ReadLine();
            //string password = Console.ReadLine();
            //account.Login(username, password);




        }
        //public static int[] ConvertToPositive(int[] num)
        //{
        //    for (int i = 0; i < num.Length; i++)
        //    {
        //        if (num[i] < 0)
        //        {
        //            num[i] = -num[i];
        //        }
        //    }
        //    return num;
        //}


        //public static string Repeat(string word, int count)
        //{
        //    string newstr = word;
        //    for(int i=0;i<count-1;i++)
        //    {
        //        newstr += word;
        //    }
        //    return newstr;
        //}



        //public static bool IsPalindrome(string str)
        //{
        //    int left = 0;
        //    int right = str.Length - 1;
        //    while (left < right)
        //    {
        //        if (str[left] != str[right])
        //        {
        //            return false;
        //        }
        //        left++;
        //        right--;
        //    }
        //    return true;

        //}



        //public static string RemoveRepetition(string str)
        //{
        //    string result = "";
        //    foreach(char c in str)
        //    {
        //        if(!result.Contains(c))
        //        {
        //            result += c;
        //        }
        //    }
        //    return result;
        //}




        //public static string ConvertToReversed(string str)
        //{
        //    char[] charArray = str.ToCharArray();
        //    Array.Reverse(charArray);
        //    return new string(charArray);
        //}




        //public static string[] DivideByGap(string str)
        //{
        //    return str.Split(' ');
        //}





        //public static string FirstFourLetters(string str)
        //{
        //    if (str.Length <= 4)
        //    {
        //        return str;
        //    }
        //    else
        //    {
        //        return str.Substring(0, 4);
        //    }
        //}



        //public static string DomainPart(string str)
        //{
        //    int atIndex = str.IndexOf('@');
        //    if (atIndex == -1 || atIndex == str.Length - 1)
        //    {
        //        return "";
        //    }
        //    return str.Substring(atIndex + 1);
        //}




        //public static bool IsAllAreSymbols(string str)
        //{
        //    foreach(char c in str)
        //    {
        //        if(!char.IsLetter(c))
        //        {
        //            return false;
        //        }
        //    }
        //    return true;
        //}




        //public static string CapitalizeLetter(string text)
        //{
        //    string newstr= "";
        //    newstr += char.ToUpper(text[0]);
        //    for (int i=1;i<text.Length;i++)
        //    {
        //        if (text[i] != char.ToLower(text[i])) 
        //        {
        //            newstr += char.ToLower(text[i]);
        //        }
        //        else
        //        {
        //            newstr += text[i];
        //        }
        //    }
        //    return newstr;
        //}




    

        //public static string[] ExtractNames(string[] fullNames)
        //{
        //    string[] names = new string[fullNames.Length];
        //    for (int i = 0; i < fullNames.Length; i++)
        //    {
        //        string[] parts = fullNames[i].Split(' ');
        //        names[i] = parts[0];
        //    }
        //    return names;
        //}






    }
    //class Account
    //{
    //    public void Login(string username, string password)
    //    {
    //        if (username == "lorem123" && password == "123456*")
    //        {
    //            Console.WriteLine("succesful login");
    //        }
    //        else
    //        {
    //            Console.WriteLine("email or password is wrong");
    //        }
    //    }
    //}

}

