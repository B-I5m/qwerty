// // //1
// // List<int> nums = new List<int>() { 1, 2, 3, 4, 5 };
// // int sum = 0;
// // foreach (var item in nums)
// // {
// //     sum += item;
// // }
// // System.Console.WriteLine($"The sum of all numbers in list is: {sum}");


// // //2
// // List<int> nums = new List<int>() { 9, 3, 5, 3, 6, 1 };
// // for (int j = 0; j < nums.Count(); j++)
// // {
// //     for (int i = 0; i < nums.Count()-1; i++)
// //     {
// //         int a = 0; 
// //         if (nums[i] < nums[i + 1])
// //         {
// //             a = nums[i];
// //             nums[i] = nums[i + 1];
// //             nums[i + 1] = a;
// //         }
// //     }
// // }
// // foreach (var item in nums)
// // {
// //     System.Console.Write(item + " ");
// // }


// //T3
// // Person person1 = new Person("Abubakr", 20);
// // Person person2 = new Person("Ali", 25);
// // Person person3 = new Person("Sara", 22);
// // List<Person> people = new List<Person>();
// // people.Add(person1);
// // people.Add(person2);
// // people.Add(person3);
// // for (int j = 0; j < people.Count(); j++)
// // {
// //     for (int i = 0; i < people.Count() - 1; i++)
// //     {
// //         if (people[i].Age > people[i + 1].Age)
// //         {
// //             Person temp = people[i];
// //             people[i] = people[i + 1];
// //             people[i + 1] = temp;
// //         }

// //     }
// // }
// // foreach (var item in people)
// // {
// //     System.Console.WriteLine($"{item.Name}. {item.Age}");
// // }
// //     public class Person
// // {
// //     public string Name { get; set; }
// //     public int Age { get; set; }

// //     public Person(string name, int age)
// //     {
// //         Name = name;
// //         Age = age;
// //     }
// // }


// //4
// // List<int> nums = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
// // for (int i = 0; i < nums.Count; i++)
// // {
// //     if (nums[i] % 2 != 0)
// //     {
// //         nums.Remove(nums[i]);
// //     }
// // }
// // foreach (var item in nums)
// // {
// //     System.Console.Write(item + " ");
// // }


// //5
// // List<string> word = new List<string>() { "hello", "world", "you" };
// // for (int i = 0; i < word.Count(); i++)
// // {
// //     word[i] = word[i].ToUpper();
// // }
// // foreach (var item in word)
// // {
// //     System.Console.WriteLine(item);
// // }


// //6
// // List<int> num = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8 };
// // int mx = -9999;
// // int mn = 9999;
// // for (int i = 0; i < num.Count; i++)
// // {
// //     if (num[i] > mx)
// //     {
// //         mx = num[i];
// //     }
// //     if (num[i] < mn)
// //     {
// //         mn = num[i];
// //     }
// // }
// // System.Console.WriteLine("min: " + mn + ". max: " + mx);


// //7
// // List<string> word = new List<string>() { "hello", "world", "how", "are", "you" };
// // int pnt = 0;
// // int xnt = 0;
// // int h = 1;
// // foreach (var item in word)
// // {
// //     bool check = true;
// //     for (int i = 0; i < item.Length; i++)
// //     {
// //         for (int j = 0; j < item.Length; j++)
// //         {
// //             if (item[i] == item[j] && i != j)
// //             {
// //                 check = false;
// //                 break;
// //             }
// //         }
// //         if (!check)
// //         {
// //             break;
// //         }
// //     }
// //         System.Console.WriteLine($"{h} - {check}");
// //         h++;
// // }


// //8
// List<Person> person = new List<Person>();
// Person person1 = new Person("Abu",18);
// Person person2 = new Person("Anis",19);
// Person person3 = new Person("Muhammad",28);
// person.Add(person1);
// person.Add(person2);
// person.Add(person3);
// int sum = 0;
// foreach (var item in person)
// {
//     sum += item.age;
// }
// System.Console.WriteLine("Средний возраст всех объектов: " + sum/person.Count);
// public class Person
// {
//     public string name { get; set; }
//     public int age { get; set; }
//     public Person(string a, int b)
//     {
//         name = a;
//         age = b;
//     }
// }
// //9
// List<int> nums1 = new List<int>() { 1, 2, 2, 3, 4, 4, 5, 1 };
// List<int> uniqueNums = new List<int>();
// foreach (var item in nums1)
// {
//     if (!uniqueNums.Contains(item))
//     {
//         uniqueNums.Add(item);
//     }
// }
// foreach (var item in uniqueNums)
// {
//     System.Console.Write(item + " ");
// }
// System.Console.WriteLine();
// //end9


// //10
// List<string> words2 = new List<string>() { "level", "world", "madam", "test", "noon" };
// foreach (var item in words2)
// {
//     bool isPal = true;
//     for (int i = 0; i < item.Length / 2; i++)
//     {
//         if (item[i] != item[item.Length - 1 - i])
//         {
//             isPal = false;
//             break;
//         }
//     }
//     System.Console.WriteLine($"{item} - {isPal}");
// }
// System.Console.WriteLine();
// //end10


// //11
// List<MyObj3> objs3 = new List<MyObj3>();
// objs3.Add(new MyObj3("a", 1));
// objs3.Add(new MyObj3("b", 2));
// objs3.Add(new MyObj3("a", 3));
// string filterName = "a";
// List<MyObj3> filtered3 = new List<MyObj3>();
// foreach (var item in objs3)
// {
//     if (item.Name == filterName)
//     {
//         filtered3.Add(item);
//     }
// }
// foreach (var item in filtered3)
// {
//     System.Console.WriteLine($"{item.Name} {item.Value}");
// }
// System.Console.WriteLine();
// //end11
// public class MyObj3
// {
//     public string Name { get; set; }
//     public int Value { get; set; }
//     public MyObj3(string n, int v)
//     {
//         Name = n;
//         Value = v;
//     }
// }


// //12
// List<string> words4 = new List<string>() { "one", "two", "three" };
// string joined4 = "";
// for (int i = 0; i < words4.Count; i++)
// {
//     joined4 += words4[i];
//     if (i != words4.Count - 1)
//     {
//         joined4 += ";";
//     }
// }
// System.Console.WriteLine(joined4);
// System.Console.WriteLine();
// //end12


// //13
// List<int> nums5 = new List<int>() { 1, 2, 3, 4, 5, 6 };
// int sum5 = 0;
// for (int i = 0; i < nums5.Count; i++)
// {
//     if (i % 2 != 0)
//     {
//         sum5 += nums5[i];
//     }
// }
// System.Console.WriteLine(sum5);
// System.Console.WriteLine();
// //end13


// //14
// List<string> words6 = new List<string>() { "hi", "world", "longestword", "cat" };
// string max6 = "";
// foreach (var item in words6)
// {
//     if (item.Length > max6.Length)
//     {
//         max6 = item;
//     }
// }
// System.Console.WriteLine(max6);
// System.Console.WriteLine();
// //end14


// //15
// List<MyObj7> objs7 = new List<MyObj7>();
// objs7.Add(new MyObj7("Charlie", 2));
// objs7.Add(new MyObj7("Alice", 1));
// objs7.Add(new MyObj7("Bob", 3));
// for (int j = 0; j < objs7.Count; j++)
// {
//     for (int i = 0; i < objs7.Count - 1; i++)
//     {
//         if (string.Compare(objs7[i].Name, objs7[i + 1].Name) > 0)
//         {
//             MyObj7 tmp = objs7[i];
//             objs7[i] = objs7[i + 1];
//             objs7[i + 1] = tmp;
//         }
//     }
// }
// foreach (var item in objs7)
// {
//     System.Console.WriteLine($"{item.Name} {item.Val}");
// }
// System.Console.WriteLine();
// //end15
// public class MyObj7
// {
//     public string Name { get; set; }
//     public int Val { get; set; }
//     public MyObj7(string n, int v)
//     {
//         Name = n;
//         Val = v;
//     }
// }


// //16
// List<int> nums8 = new List<int>() { 1, 2, 3, 4, 5, 6, 7 };
// int target8 = 7;
// for (int i = 0; i < nums8.Count; i++)
// {
//     for (int j = i + 1; j < nums8.Count; j++)
//     {
//         if (nums8[i] + nums8[j] == target8)
//         {
//             System.Console.WriteLine($"{nums8[i]} + {nums8[j]} = {target8}");
//         }
//     }
// }
// System.Console.WriteLine();
// //end16


// //17
// List<MyObj9> objs9 = new List<MyObj9>();
// objs9.Add(new MyObj9("a", 10));
// objs9.Add(new MyObj9("b", 20));
// objs9.Add(new MyObj9("c", 30));
// int sum9 = 0;
// foreach (var item in objs9)
// {
//     sum9 += item.Age;
// }
// double avg9 = (double)sum9 / objs9.Count;
// List<MyObj9> filtered9 = new List<MyObj9>();
// foreach (var item in objs9)
// {
//     if (item.Age > avg9)
//     {
//         filtered9.Add(item);
//     }
// }
// foreach (var item in filtered9)
// {
//     System.Console.WriteLine($"{item.Name} {item.Age}");
// }
// System.Console.WriteLine();
// //end17
// public class MyObj9
// {
//     public string Name { get; set; }
//     public int Age { get; set; }
//     public MyObj9(string n, int a)
//     {
//         Name = n;
//         Age = a;
//     }
// }


// //18
// List<string> words10 = new List<string>() { "apple", "banana", "testword", "cat" };
// string sub10 = "test";
// for (int i = 0; i < words10.Count;)
// {
//     if (words10[i].Contains(sub10))
//     {
//         words10.RemoveAt(i);
//     }
//     else
//     {
//         i++;
//     }
// }
// foreach (var item in words10)
// {
//     System.Console.WriteLine(item);
// }
// System.Console.WriteLine();
// //end18


// //19
// List<int> nums11 = new List<int>() { -1, 2, -3, 4, -5 };
// for (int i = 0; i < nums11.Count; i++)
// {
//     if (nums11[i] < 0)
//     {
//         nums11[i] = -nums11[i];
//     }
// }
// foreach (var item in nums11)
// {
//     System.Console.Write(item + " ");
// }
// System.Console.WriteLine();
// //end19


// //20
// List<MyObj12> objs12 = new List<MyObj12>();
// objs12.Add(new MyObj12("x", 1));
// objs12.Add(new MyObj12("y", 2));
// objs12.Add(new MyObj12("x", 3));
// objs12.Add(new MyObj12("y", 4));
// Dictionary<string, List<MyObj12>> groups12 = new Dictionary<string, List<MyObj12>>();
// foreach (var item in objs12)
// {
//     if (!groups12.ContainsKey(item.Group))
//     {
//         groups12[item.Group] = new List<MyObj12>();
//     }
//     groups12[item.Group].Add(item);
// }
// foreach (var key in groups12.Keys)
// {
//     System.Console.WriteLine($"Group: {key}");
//     foreach (var item in groups12[key])
//     {
//         System.Console.WriteLine($"{item.Group} {item.Val}");
//     }
// }
// System.Console.WriteLine();
// //end20
// public class MyObj12
// {
//     public string Group { get; set; }
//     public int Val { get; set; }
//     public MyObj12(string g, int v)
//     {
//         Group = g;
//         Val = v;
//     }
// }
