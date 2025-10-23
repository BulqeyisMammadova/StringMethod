namespace CustomContains
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Sentence:");
            string sentence = "Bu bir custom contains methodudur";
            Console.WriteLine("Enter a word:");
            string word = Console.ReadLine();
            Console.WriteLine(CapitalizeSentence(sentence));
            Console.WriteLine(CustomContainer(sentence, word));

            static bool CustomContainer(string sentence, string word) 
            {
                string newSentence = "";
                for (int i = 0; i < sentence.Length; i++)
                {
                    newSentence += ToLower(sentence[i]);
                }

                string newWord = "";
                for(int i =0; i < word.Length; i++)
                {
                    newWord+= ToLower(word[i]);
                }

                bool result = false;
                for (int i = 0; i <= newSentence.Length - newWord.Length; i++) 
                {
                    string findWord = "";
                    for (int j = 0; j < newWord.Length; j++) 
                    {
                        findWord += newSentence[i + j];
                    }
                    if (findWord == newWord) 
                    { 
                        result = true;
                        break;
                    }
                }
                return result;
            }




           static string CapitalizeSentence(string sentence) 
           {
                string newSentence = "";
                if (IsLetter(sentence[0]))
                {
                    newSentence += ToUpper(sentence[0]);
                }
                else 
                { 
                    newSentence +=sentence[0];
                }
                for (int i = 1; i < sentence.Length; i++)
                {
                        if (IsLetter(sentence[i]))
                        {
                            newSentence += ToLower(sentence[i]);
                        }
                        else 
                        { 
                            newSentence += sentence[i];
                        }
                }
                return newSentence;            
           }




            static bool IsLetter(char c)
            {
                return (c>='a'&& c<='z') || (c>='A'&& c<='Z');
            }
            static char ToLower(char c)
            {
                if (c >= 'A' && c <= 'Z') 
                {
                    return (char)(c + 32);
                }
                return c;
            }
            static char ToUpper(char c)
            {
                if(c>='a'&& c <= 'z')
                {
                    return (char)(c - 32);
                }
                return c;
            }
            
           
        }
    }
}
