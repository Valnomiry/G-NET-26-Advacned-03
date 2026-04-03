namespace AdvanceC_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Exercise 1: Student Grade Manager

            Console.WriteLine("Exercise 1: Student Grade Manager");
            //Create a program that manages student grades using One Of Collections
            //1.Create a Collection with these grades: 85, 92, 78, 95, 88, 70, 100, 65
            //2.Print the collection, Count, first and last grade
            //3.Sort the grades ascending, then print
            //4.Get the first grade above 90
            //5.Get all grades below 75(failing grades)
            //6.Remove all failing grades(below 75)
            //7.Check if any grade equals 100
            //8.Create a List<string> where each grade becomes "Grade: X"

            //Answer:
            //1
            var grades = new List<int> { 85, 92, 78, 95, 88, 70, 100, 65 };
            //2
            Console.WriteLine("Grades: " + string.Join(", ", grades));
            Console.WriteLine("Count: " + grades.Count);
            Console.WriteLine("First Grade: " + grades.First());
            Console.WriteLine("Last Grade: " + grades.Last());

            //3
            grades.Sort();
            Console.WriteLine("Sorted Grades: " + string.Join(", ", grades));

            //4
            var firstGradeAbove90 = grades.FirstOrDefault(g => g > 90);
            Console.WriteLine("First Grade Above 90: " + firstGradeAbove90);

            //5
            var failingGrades = grades.Where(g => g < 75).ToList();
            Console.WriteLine("Failing Grades: " + string.Join(", ", failingGrades));


            //6
            grades.RemoveAll(g => g < 75);
            Console.WriteLine("Grades After Removing Failing: " + string.Join(", ", grades));

            //7
            bool hasPerfectScore = grades.Contains(100);
            Console.WriteLine("Contains Grade 100: " + hasPerfectScore);

            //8
            var gradeStrings = grades.Select(g => $"Grade: {g}").ToList();
            Console.WriteLine("Grade Strings: " + string.Join(", ", gradeStrings));

            #endregion

            #region Exercise 2: Leaderboard

            Console.WriteLine("\nExercise 2: Leaderboard");
            //Create a leaderboard that automatically sorts players by score.
            //1.Add: 500 = "Ahmed", 200 = "Sara", 800 = "Ali", 350 = "Mona"
            //2.Print all entries(they should be sorted by score automatically)
            //3.Access the first key and first value
            //4.Check if score 500 exists
            //5.Safely get the player with score 999
            //6.Remove the player with score 200 and print the updated list

            //1
            var leaderboard = new SortedDictionary<int, string>
            {
                { 500, "Ahmed" },
                { 200, "Sara" },
                { 800, "Ali" },
                { 350, "Mona" }
            };


            //2
            Console.WriteLine("Leaderboard:");
            foreach (var entry in leaderboard)
            {
                Console.WriteLine($"Score: {entry.Key}, Player: {entry.Value}");
            }


            //3
            var firstEntry = leaderboard.First();
            Console.WriteLine($"First Entry - Score: {firstEntry.Key}, Player: {firstEntry.Value}");

            //4
            bool hasScore500 = leaderboard.ContainsKey(500);
            Console.WriteLine("Contains Score 500: " + hasScore500);

            //5
            if (leaderboard.TryGetValue(999, out var player))
            {
                Console.WriteLine("Player with Score 999: " + player);
            }
            else
            {
                Console.WriteLine("Player with Score 999 not found.");
            }

            //6
            leaderboard.Remove(200);
            Console.WriteLine("Updated Leaderboard:");
            foreach (var entry in leaderboard)
            {
                Console.WriteLine($"Score: {entry.Key}, Player: {entry.Value}");
            }


            #endregion


            #region Exercise 3: Phone Book

            Console.WriteLine("\nExercise 3: Phone Book");

            //Build a phone book application.
            //1.Create a Collection  with 4 contacts(name → phone number)
            //2.Add a new contact using [] syntax (add or update)
            //3.Try adding a duplicate using .Add() — catch the exception and print the error
            //4.Try adding a duplicate using .TryAdd() — print whether it succeeded
            //5.Search for a contact that doesn’t exist
            //6.Get a contact with a fallback of "Not Found"
            //7.Print all Keys on one line, then all Values on another line

            //1
            var phoneBook = new Dictionary<string, string> { { "Ahmed", "123-456-7890" }, { "Sara", "234-567-8901" }, { "Ali", "345-678-9012" }, { "Mona", "456-789-0123" } };

            //2
            phoneBook["Omar"] = "567-890-1234"; // Add new

            //3
            try
            {
                phoneBook.Add("Ahmed", "123-456-7890"); // Duplicate
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            //4
            bool added = phoneBook.TryAdd("Sara", "234-567-8901");
            Console.WriteLine("TryAdd Sara: " + added);

            //5
            if (phoneBook.TryGetValue("NonExistent", out var number)) { Console.WriteLine(number); }

            //6
            var contact = phoneBook.GetValueOrDefault("NonExistent", "Not Found");
            Console.WriteLine("Contact: " + contact);

            //7
            Console.WriteLine("Names: " + string.Join(", ", phoneBook.Keys));
            Console.WriteLine("Numbers: " + string.Join(", ", phoneBook.Values));

            #endregion


            #region Exercise 4: Unique Email Validator

            Console.WriteLine("\nExercise 4: Unique Email Validator");

            //Use Collection to manage unique email addresses.
            //1.Create a HashSet<string> with a case -insensitive comparer: new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            //2.Add these emails: "ahmed@test.com", "AHMED@test.com", "sara@test.com", "Sara@Test.Com"
            //3.Print Count — how many are actually stored? Explain why.
            //4.Create two sets: Set A = { 1, 2, 3, 4, 5 } and Set B = { 4,5,6,7,8}
            //5.Print the result of: UnionWith, IntersectWith, ExceptWith
            //6.Use IsSubsetOf to check if { 1,2} is a subset of Set A


            //1
            var emailSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            //2
            emailSet.Add("ahmed@test.com");
            emailSet.Add("AHMED@test.com");
            emailSet.Add("sara@test.com");
            emailSet.Add("Sara@Test.Com");

            //3
            Console.WriteLine("Email Count: " + emailSet.Count); // Only 2 unique emails due to case-insensitive comparer


            //4
            var a = new HashSet<int> { 1, 2, 3, 4, 5 };
            var b = new HashSet<int> { 4, 5, 6, 7, 8 };


            //5
            var union = new HashSet<int>(a);
            union.UnionWith(b);
            Console.WriteLine("Union: " + string.Join(", ", union));

            var intersect = new HashSet<int>(a);
            intersect.IntersectWith(b);
            Console.WriteLine("Intersect: " + string.Join(", ", intersect));

            var except = new HashSet<int>(a);
            except.ExceptWith(b);
            Console.WriteLine("Except: " + string.Join(", ", except));

            //6
            var subset = new HashSet<int> { 1, 2 };
            bool isSubset = subset.IsSubsetOf(a);
            Console.WriteLine("Is Subset: " + isSubset);
            #endregion


            #region Exercise 5: Print Queue Simulator

            Console.WriteLine("\nExercise 5: Print Queue Simulator");



            //Simulate a printer queue
            //Create a Queue<string> and enqueue 5 documents: "Report.pdf", "Invoice.pdf", "Letter.docx", "Resume.pdf", "Photo.jpg"
            //1.Print the queue contents and Count
            //2.Use Peek to see which document will print next(without removing)
            //3.Process the queue: Dequeue each document and print "Printing: [name]"
            //4.Try TryDequeue on the now-empty queue — what happens?


            var printQueue = new Queue<string>();
            printQueue.Enqueue("Report.pdf");
            printQueue.Enqueue("Invoice.pdf");
            printQueue.Enqueue("Letter.docx");
            printQueue.Enqueue("Resume.pdf");
            printQueue.Enqueue("Photo.jpg");

            //1

            Console.WriteLine("Print Queue: " + string.Join(", ", printQueue));
            Console.WriteLine("Queue Count: " + printQueue.Count);

            //2
            Console.WriteLine("Next Document: " + printQueue.Peek());

            //3
            while (printQueue.Count > 0)
            {
                var document = printQueue.Dequeue();
                Console.WriteLine("Printing: " + document);
            }

            //4
            if (!printQueue.TryDequeue(out var emptyDocument))
            {
                Console.WriteLine("Queue is empty, no document to print.");
            }




            #endregion


            #region Exercise 6: Browser History (Undo)


            //Simulate browser back / forward
            //Create a Stack<string> for browser history
            //1.Push 5 URLs: "google.com", "github.com", "stackoverflow.com", "youtube.com", "claude.ai"
            //2.Use Peek to see the current page(top of stack)
            //3.Press "back" 3 times using Pop — print each page you leave
            //4.Print the current page after going back
            //5.Try TryPop on an empty stack — what happens?


            var browserHistory = new Stack<string>();
            //1
            browserHistory.Push("google.com");
            browserHistory.Push("github.com");
            browserHistory.Push("stackoverflow.com");
            browserHistory.Push("youtube.com");
            browserHistory.Push("claude.ai");

            //2
            Console.WriteLine("Current Page: " + browserHistory.Peek());

            //3
            for (int i = 0; i < 3; i++)
            {
                var page = browserHistory.Pop();
                Console.WriteLine("Going Back From: " + page);
            }

            //4
            Console.WriteLine(browserHistory.Count > 0 ? "Current Page After Going Back: " + browserHistory.Peek() : "No pages left in history.");
            browserHistory= new Stack<string>();

            //5
            Console.WriteLine( browserHistory.TryPop(out var emptyPage) ? "Popped Page: " + emptyPage : "Stack is empty, no page to pop.");
            //when stack is empty TryPop returns false and does not throw an exception, allowing us to handle the empty case gracefully.

            #endregion
        }
    }
}
