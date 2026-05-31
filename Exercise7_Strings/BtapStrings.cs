using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Text;
using System.Timers;
using Microsoft.VisualBasic;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Exercise7_Strings
{
    internal class BtapStrings
    {
        static void Main (string[] args)
        {
            //-to input a string and print it.
            Console.WriteLine("Nhap chuoi");
            string chuoi = Console.ReadLine();
            Console.WriteLine($"Chuoi vua nhap la :{chuoi}");
            //-to find the length of a string without using a library function.
            int dd = dodai(chuoi);
            Console.WriteLine($"Do dai cua chuoi la :{dd}");
            static int dodai( string chuoi )
            {
                int count = 0;
                foreach (char c in chuoi)
                {
                    count++;
                }
                return count;
            }
            //- to separate individual characters from a string
            static void  inmoidong( string chuoi )
            {
                foreach (char c in chuoi)
                {
                    Console.WriteLine(c);

                }
            }
            inmoidong(chuoi );
            //- to print individual characters of the string in reverse order.
            Console.WriteLine("Cau khi dao nguoc cac chu cai la:");
            static void daonguoc(string chuoi)
            {
                for(int i = 0; i < chuoi.Length; i++ )
                {
                    Console.Write(chuoi[chuoi.Length - 1 - i]);
                }
            }
            daonguoc(chuoi);
            //-to count the total number of words in a string.
            static void demtu(string chuoi)
            {
                char[] ngat = " .,!;".ToArray();
                string[] tu = chuoi.Split(ngat, StringSplitOptions.RemoveEmptyEntries);
                Console.WriteLine($"\nSo tu trong chuoi la {tu.Length}");
                foreach (string h in tu)
                {  Console.WriteLine(h); }
            }
            demtu(chuoi);
            //- to compare two strings without using a string library functions.
            static void sosanh(string chuoi)
            {
                Console.WriteLine("Nhap chuoi thu 2:");
                string chuoi2 = Console.ReadLine();

                bool giongnhau = true;

                if (dodai(chuoi) != dodai(chuoi2))
                {
                    giongnhau = false;
                }
                else
                {
                    for (int i = 0; i < dodai(chuoi); i++)
                    {
                        if (chuoi[i] != chuoi2[i])
                        {
                            giongnhau = false;
                            break;
                        }
                    }
                }

                if (giongnhau)
                    Console.WriteLine("Hai chuoi giong nhau");
                else
                    Console.WriteLine("Hai chuoi khac nhau");
            }
            sosanh(chuoi);
            //- to count the number of alphabets, digits and special characters in a string.
            static void demkitu(string chuoi)
            {
                int chu = 0, so = 0, dacbiet = 0;

                foreach (char c in chuoi)
                {
                    if ((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z'))
                        chu++;
                    else if (c >= '0' && c <= '9')
                        so++;
                    else if (c != ' ')
                        dacbiet++;
                }

                Console.WriteLine($"So chu cai: {chu}");
                Console.WriteLine($"So chu so: {so}");
                Console.WriteLine($"So ky tu dac biet: {dacbiet}");
            }
            demkitu(chuoi);
            //- to count the number of vowels or consonants in a string.
            static void demnguyenamphuam(string chuoi)
            {
                int nguyenam = 0, phuam = 0;

                foreach (char c in chuoi)
                {
                    if ((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z'))
                    {
                        if (c == 'a' || c == 'A' ||
                            c == 'e' || c == 'E' ||
                            c == 'i' || c == 'I' ||
                            c == 'o' || c == 'O' ||
                            c == 'u' || c == 'U')
                            nguyenam++;
                        else
                            phuam++;
                    }
                }

                Console.WriteLine($"So nguyen am: {nguyenam}");
                Console.WriteLine($"So phu am: {phuam}");
            }
            demnguyenamphuam(chuoi);
            //- to check whether a given substring is present in the given string.
            static void kiemtrasub(string chuoi)
            {
                Console.WriteLine("Nhap chuoi con:");
                string sub = Console.ReadLine();
                bool tontai = false;

                for (int i = 0; i <= dodai(chuoi) - dodai(sub); i++)
                {
                    int j;
                    for (j = 0; j < dodai(sub); j++)
                    {
                        if (chuoi[i + j] != sub[j])
                            break;
                    }

                    if (j == dodai(sub))
                    {
                        tontai = true;
                        break;
                    }
                }

                if (tontai)
                    Console.WriteLine("Chuoi con ton tai");
                else
                    Console.WriteLine("Chuoi con khong ton tai");
            }
            kiemtrasub(chuoi);
            //- to search for the position of a substring within a string.
            static void timvitri(string chuoi)
            {
                Console.WriteLine("Nhap chuoi con:");
                string sub = Console.ReadLine();
                int vitri = -1;

                for (int i = 0; i <= dodai(chuoi) - dodai(sub); i++)
                {
                    int j;
                    for (j = 0; j < dodai(sub); j++)
                    {
                        if (chuoi[i + j] != sub[j])
                            break;
                    }

                    if (j == dodai(sub))
                    {
                        vitri = i;
                        break;
                    }
                }

                Console.WriteLine($"Vi tri: {vitri}");
            }
            timvitri(chuoi);
            //- to check whether a character is an alphabet and not and if so, check for the case.
            static void kiemtrakitu()
            {
                Console.WriteLine("Nhap ki tu:");
                char kitu = Console.ReadLine()[0];

                if (kitu >= 'A' && kitu <= 'Z')
                    Console.WriteLine("La chu hoa");
                else if (kitu >= 'a' && kitu <= 'z')
                    Console.WriteLine("La chu thuong");
                else
                    Console.WriteLine("Khong phai chu cai");
            }
            kiemtrakitu();
            //- to find the number of times a substring appears in a given string.
            static void demsolan(string chuoi)
            {
                Console.WriteLine("Nhap chuoi con:");
                string sub = Console.ReadLine();
                int dem = 0;

                for (int i = 0; i <= dodai(chuoi) - dodai(sub); i++)
                {
                    int j;
                    for (j = 0; j < dodai(sub); j++)
                    {
                        if (chuoi[i + j] != sub[j])
                            break;
                    }

                    if (j == dodai(sub))
                        dem++;
                }

                Console.WriteLine($"So lan xuat hien: {dem}");
            }
            demsolan(chuoi);
            //to insert a substring before the first occurrence of a string.
            static void chenchuoi(string chuoi)
            {
                Console.WriteLine("Nhap chuoi can tim:");
                string sub = Console.ReadLine();

                Console.WriteLine("Nhap chuoi can chen:");
                string chen = Console.ReadLine();

                int vitri = -1;

                for (int i = 0; i <= dodai(chuoi) - dodai(sub); i++)
                {
                    int j;
                    for (j = 0; j < dodai(sub); j++)
                    {
                        if (chuoi[i + j] != sub[j])
                            break;
                    }

                    if (j == dodai(sub))
                    {
                        vitri = i;
                        break;
                    }
                }

                if (vitri != -1)
                {
                    string ketqua = "";

                    for (int i = 0; i < vitri; i++)
                        ketqua += chuoi[i];

                    ketqua += chen;

                    for (int i = vitri; i < dodai(chuoi); i++)
                        ketqua += chuoi[i];

                    Console.WriteLine($"Chuoi sau khi chen: {ketqua}");
                }
                else
                {
                    Console.WriteLine("Khong tim thay chuoi con");
                }
            }
            chenchuoi(chuoi);
        }
    }
}
