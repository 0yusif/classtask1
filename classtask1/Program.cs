using System.Diagnostics.Metrics;
using System;
using System.Reflection.Metadata;
using classtask1.models;

//1.Person: İnsanların əsas məlumatlarını saxlayır. Name və Age private field -lərdir.Getter və setter metodları vasitəsilə onlara çıxış verilir. DisplayInfo() metodu ad və yaşı ekrana çap edir.

//Student: Person - dan miras alır. Grade private field -dir, getter / setter metodları ilə idarə olunur. Study() metodu tələbənin dərs oxuduğunu göstərəcək.

//Teacher: Person - dan miras alır. Subject private field -dir, getter / setter metodları ilə idarə olunur. Teach() metodu müəllimin dərs dediyini göstərəcək.

class Program
{

    static void Main(string[] args)
    {
        Person p1 = new Person();
        p1.Name = "Riad";
        p1.Surname = "Memisov";
        p1.Age = 30;
        p1.DisplayInfo();

        Student s1 = new Student();
        s1.Name = "Yusif";
        s1.Surname = "Kerimov";
        s1.Age = 22;
        s1.Grade = 20;
        s1.DisplayInfo();
        s1.ToString();

        Teacher t1 = new Teacher();
        t1.Name = "Neriman";
        t1.Surname = "aliyev";
        t1.Age = 33;
        t1.Subject = "riyaziyyat";
        t1.DisplayInfo();
        t1.Teach();


        //        2.1 Verilən iki ədədin yerini dəyişdirən metod yazın.(üçüncü dəyişən yaradılmamalıdır)   a =6 b =8 

        //2.2 Verilmiş radius üçün dairənin sahəsini və çevrəsini out parametr vasitəsilə qaytaran metod yazın.

        //2.3 Metod bir int qəbul edir və ref ilə onun dəyərini 10 % artırır.

        //2.4 Verilmiş ədəd üçün out parametr vasitəsilə rəqəmlərin tərsini qaytarın.(Məsələn, 123 → 321.)

        //2.5 Bir metod yazın ki, birinci string-i ref ilə qəbul etsin və params string[]
        //istifadə edərək istədiyiniz qədər əlavə string-i birləşdirib nəticəni ilk string-də saxlasın(string.Concat kimi işləsin)



        int a = 6;
        int b = 8;
        swap(ref a, ref b);


        double r = 2;
        double s, l;
        CircleCalculator(r, out s, out l);


        double k = 2;
        Percentage(ref k);

        

         string f = "Salam ";

        ConcatStrings(ref f, "dunya", "!", " necesen");

         Console.WriteLine(f);
        



        int result;

        ReverseNumber(123, out result);

        Console.WriteLine(result);

    }

    //2.5 Bir metod yazın ki, birinci string-i ref ilə qəbul etsin və params string[]
    //istifadə edərək istədiyiniz qədər əlavə string-i birləşdirib nəticəni ilk string-də saxlasın(string.Concat kimi işləsin)


    static void ConcatStrings(ref string first, params string[] arr)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            first = first + arr[i];
        }
    }


    //2.4 Verilmiş ədəd üçün out parametr vasitəsilə rəqəmlərin tərsini qaytarın.(Məsələn, 123 → 321.)


    static void ReverseNumber(int n, out int result)
    {
        result = 0;

        while (n > 0)
        {
            int number = n % 10;
            result = result * 10 + number;
            n = n / 10;
        }
    }
    //2.3 Metod bir int qəbul edir və ref ilə onun dəyərini 10 % artırır.

    static void Percentage(ref double k)
    {
        k = k * 1.1;
        Console.WriteLine(k);
    }


    //        2.1 Verilən iki ədədin yerini dəyişdirən metod yazın.(üçüncü dəyişən yaradılmamalıdır)   a =6 b =8 

    static void swap(ref int a, ref int b)
    {
        Console.WriteLine($" a: {a} b = {b}");
        a = a + b;
        b = a - b;
        a = a - b;
        Console.WriteLine($" a: {a} b = {b}");


    }


    //2.2 Verilmiş radius üçün dairənin sahəsini və çevrəsini out parametr vasitəsilə qaytaran metod yazın.

    static void CircleCalculator(double r, out double s, out double l)
    {
        s = 3 * r * r;
        l = 6 * r;
        Console.WriteLine($"sahe: {s}\nuzuluq: {l}");
    }





}