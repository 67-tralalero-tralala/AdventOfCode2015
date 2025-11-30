// See https://aka.ms/new-console-template for more information
using four;
using System.Security.Cryptography;
using System.Text;


int num = 0;
int min = 1;
int max = 9999999;
string equalTo = "000000";//or set it to 00000 for part one

string source="";
string hash="";
for (int i = min; i < max; i++)
    {
    using MD5 md5 = MD5.Create();
    source = $"{Input.input}{i}";
    hash = GetHash(md5, source);
    string tempNum = hash.Substring(0, equalTo.Length);
    if (tempNum.Equals(equalTo))
        {
        num = i;
        break;
        }
    }


Console.WriteLine($"The SHA256 hash of {source} is: {hash}. The num is:{num}");


static string GetHash(HashAlgorithm hashAlgorithm, string input)
    {

    // Convert the input string to a byte array and compute the hash.
    byte[] data = hashAlgorithm.ComputeHash(Encoding.UTF8.GetBytes(input));

    // Create a new Stringbuilder to collect the bytes
    // and create a string.
    return Convert.ToHexString(data);
    }