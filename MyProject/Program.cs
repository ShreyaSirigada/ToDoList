using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace ConsoleTodoList
{
    public enum Priority
    {
        Low,
        Medium,
        High
    }

    public enum SortMode
    {
        ByStartTime = 1,
        ByPriority = 2
    }

    public class TodoTask
    {
        public string Title { get; set; } = "";
        public string Category { get; set; } = "General";
        public bool IsCompleted { get; set; } = false;
        public Priority Priority { get; set; } = Priority.Low;

        // Scheduling
        public DateTime PlannedStart { get; set; } = DateTime.Today;
        public int PlannedDurationMinutes { get; set; } = 30; // expected duration
        public DateTime? ActualEnd { get; set; } = null;      // when you really finished

        // Calculated end time based on plan
        public DateTime PlannedEnd => PlannedStart.AddMinutes(PlannedDurationMinutes);
    }

    class Program
    {
        private static readonly string filePath = "tasks.json";
        private static readonly List<TodoTask> tasks = new();
        private static SortMode currentSortMode = SortMode.ByStartTime;

        static void Main()
        {
            LoadTasks();
            SortTasks();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== TO-DO SCHEDULER ===\n");

                ShowStatsSummary();
                Console.WriteLine();
                ShowTasks();

                Console.WriteLine("\nMenu:");
                Console.WriteLine("1. Add task");
                Console.WriteLine("2. Mark task as completed");
                Console.WriteLine("3. Delete task");
                Console.WriteLine("4. Search tasks");
                Console.WriteLine("5. Change sort mode (current: {0})", currentSortMode);
                Console.WriteLine("6. Save & Exit");
                Console.Write("\nChoose an option (1–6): ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        AddTask();
                        break;
                    case "2":
                        CompleteTask();
                        break;
                    case "3":
                        DeleteTask();
                        break;
                    case "4":
                        SearchTasks();
                        break;
                    case "5":
                        ChangeSortMode();
                        break;
                    case "6":
                        SaveTasks();
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Press any key to try again...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        // ---------- Helper to truncate long text so columns stay aligned ----------
        static string Truncate(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return "";
            return value.Length <= maxLength ? value : value.Substring(0, maxLength - 3) + "...";
        }

        // ---------------- STATS ----------------

        static void ShowStatsSummary()
        {
            int total = tasks.Count;
            int completed = tasks.Count(t => t.IsCompleted);
            int pending = total - completed;
            int overdue = tasks.Count(t => !t.IsCompleted && DateTime.Now > t.PlannedEnd);

            int onTimeCount = tasks.Count(t =>
                t.IsCompleted &&
                t.ActualEnd.HasValue &&
                t.ActualEnd.Value <= t.PlannedEnd);

            double onTimePercent = completed == 0 ? 0 : (onTimeCount * 100.0 / completed);

            Console.WriteLine("Summary:");
            Console.WriteLine("  Total tasks    : {0}", total);
            Console.WriteLine("  Completed      : {0}", completed);
            Console.WriteLine("  Pending        : {0}", pending);
            Console.WriteLine("  Overdue        : {0}", overdue);
            Console.WriteLine("  On-time finish : {0:F1}%\n", onTimePercent);
        }

        // ---------------- DISPLAY ----------------

        static void ShowTasks()
        {
            if (tasks.Count == 0)
            {
                Console.WriteLine("No tasks scheduled.");
                return;
            }

            // Header
            Console.WriteLine(
                "{0,-3} {1,-22} {2,-10} {3,-8} {4,-12} {5,-8} {6,-12} {7,-8} {8,-8} {9,-18}",
                "No", "Title", "Category", "Priority",
                "Start Date", "Start", "End Date", "End",
                "Status", "Time Info");

            Console.WriteLine(
                "{0,-3} {1,-22} {2,-10} {3,-8} {4,-12} {5,-8} {6,-12} {7,-8} {8,-8} {9,-18}",
                "---", "----------------------", "----------", "--------",
                "------------", "------", "------------", "------",
                "--------", "------------------");

            var now = DateTime.Now;

            for (int i = 0; i < tasks.Count; i++)
            {
                var t = tasks[i];

                // Basic status (Done / Pending)
                string status = t.IsCompleted ? "Done" : "Pending";

                // Time info (separate from status)
                string timeInfo;
                if (!t.IsCompleted)
                {
                    if (now > t.PlannedEnd)
                    {
                        var delay = now - t.PlannedEnd;
                        timeInfo = $"Late +{delay.TotalMinutes:F0} min";
                    }
                    else
                    {
                        var remaining = t.PlannedEnd - now;
                        timeInfo = $"{remaining.TotalMinutes:F0} min left";
                    }
                }
                else
                {
                    if (t.ActualEnd == null)
                    {
                        timeInfo = "Done";
                    }
                    else
                    {
                        var overrun = t.ActualEnd.Value - t.PlannedEnd;
                        if (overrun.TotalMinutes > 1)
                            timeInfo = $"+{overrun.TotalMinutes:F0} min";
                        else if (overrun.TotalMinutes < -1)
                            timeInfo = $"{Math.Abs(overrun.TotalMinutes):F0} min early";
                        else
                            timeInfo = "On time";
                    }
                }

                // Color coding
                var originalColor = Console.ForegroundColor;

                if (t.IsCompleted)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                }
                else
                {
                    if (now > t.PlannedEnd)
                        Console.ForegroundColor = ConsoleColor.Red; // overdue
                    else
                    {
                        Console.ForegroundColor = t.Priority switch
                        {
                            Priority.High => ConsoleColor.Yellow,
                            Priority.Medium => ConsoleColor.Cyan,
                            _ => ConsoleColor.White
                        };
                    }
                }

                Console.WriteLine(
                    "{0,-3} {1,-22} {2,-10} {3,-8} {4,-12} {5,-8} {6,-12} {7,-8} {8,-8} {9,-18}",
                    i + 1,
                    Truncate(t.Title, 22),
                    Truncate(t.Category, 10),
                    t.Priority,
                    t.PlannedStart.ToString("dd-MM-yyyy"),
                    t.PlannedStart.ToString("HH:mm"),
                    t.PlannedEnd.ToString("dd-MM-yyyy"),
                    t.PlannedEnd.ToString("HH:mm"),
                    status,
                    timeInfo);

                Console.ForegroundColor = originalColor;
            }
        }

        // ---------------- ADD TASK ----------------

        static void AddTask()
        {
            Console.Write("\nTask title: ");
            string title = Console.ReadLine() ?? "";

            Console.Write("Category (e.g., Work/Study/Personal) or Enter for 'General': ");
            string category = Console.ReadLine() ?? "";
            if (string.IsNullOrWhiteSpace(category))
                category = "General";

            Console.Write("Priority (1=Low, 2=Medium, 3=High): ");
            string pInput = Console.ReadLine() ?? "";
            Priority priority = pInput switch
            {
                "2" => Priority.Medium,
                "3" => Priority.High,
                _ => Priority.Low
            };

            Console.Write("Planned start date (dd-MM-yyyy) or Enter for today: ");
            string dateInput = Console.ReadLine() ?? "";
            DateTime date = DateTime.Today;
            if (!string.IsNullOrWhiteSpace(dateInput) &&
                !DateTime.TryParse(dateInput, out date))
            {
                Console.WriteLine("Invalid date. Using today.");
                date = DateTime.Today;
            }

            Console.Write("Planned start time (HH:mm) or Enter for now: ");
            string timeInput = Console.ReadLine() ?? "";
            DateTime now = DateTime.Now;
            TimeSpan timeOfDay = now.TimeOfDay;
            if (!string.IsNullOrWhiteSpace(timeInput) &&
                !TimeSpan.TryParse(timeInput, out timeOfDay))
            {
                Console.WriteLine("Invalid time. Using current time.");
                timeOfDay = now.TimeOfDay;
            }

            DateTime plannedStart = date.Date + timeOfDay;

            Console.Write("Expected duration in minutes: ");
            if (!int.TryParse(Console.ReadLine(), out int minutes) || minutes <= 0)
            {
                Console.WriteLine("Invalid duration. Using 30 minutes.");
                minutes = 30;
            }

            var task = new TodoTask
            {
                Title = title,
                Category = category,
                Priority = priority,
                PlannedStart = plannedStart,
                PlannedDurationMinutes = minutes,
                IsCompleted = false,
                ActualEnd = null
            };

            tasks.Add(task);
            SortTasks();
            SaveTasks();

            Console.WriteLine("Task added. Press any key to continue...");
            Console.ReadKey();
        }

        // ---------------- COMPLETE TASK ----------------

        static void CompleteTask()
        {
            if (tasks.Count == 0)
            {
                Console.WriteLine("\nNo tasks to complete. Press any key to continue...");
                Console.ReadKey();
                return;
            }

            Console.Write("\nEnter task number to mark as completed: ");
            if (!int.TryParse(Console.ReadLine(), out int index) ||
                index < 1 || index > tasks.Count)
            {
                Console.WriteLine("Invalid task number. Press any key to continue...");
                Console.ReadKey();
                return;
            }

            var task = tasks[index - 1];
            DateTime actualEnd = DateTime.Now;

            task.IsCompleted = true;
            task.ActualEnd = actualEnd;

            DateTime plannedEnd = task.PlannedEnd;
            TimeSpan diff = actualEnd - plannedEnd;

            if (diff.TotalMinutes > 1)
            {
                Console.WriteLine($"You exceeded the planned time by {diff.TotalMinutes:F0} minutes.");

                // Push all remaining tasks forward by the extra delay
                for (int i = index; i < tasks.Count; i++)
                {
                    tasks[i].PlannedStart = tasks[i].PlannedStart.Add(diff);
                }

                Console.WriteLine("Next tasks have been shifted forward accordingly.");
            }
            else if (diff.TotalMinutes < -1)
            {
                Console.WriteLine($"You finished {Math.Abs(diff.TotalMinutes):F0} minutes earlier than planned.");
                Console.WriteLine("Schedule kept the same (you have buffer time).");
            }
            else
            {
                Console.WriteLine("You finished on time!");
            }

            SortTasks();
            SaveTasks();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }

        // ---------------- DELETE TASK ----------------

        static void DeleteTask()
        {
            if (tasks.Count == 0)
            {
                Console.WriteLine("\nNo tasks to delete. Press any key to continue...");
                Console.ReadKey();
                return;
            }

            Console.Write("\nEnter task number to delete: ");
            if (!int.TryParse(Console.ReadLine(), out int index) ||
                index < 1 || index > tasks.Count)
            {
                Console.WriteLine("Invalid task number. Press any key to continue...");
                Console.ReadKey();
                return;
            }

            tasks.RemoveAt(index - 1);
            SaveTasks();

            Console.WriteLine("Task deleted. Press any key to continue...");
            Console.ReadKey();
        }

        // ---------------- SEARCH ----------------

        static void SearchTasks()
        {
            if (tasks.Count == 0)
            {
                Console.WriteLine("\nNo tasks to search. Press any key to continue...");
                Console.ReadKey();
                return;
            }

            Console.Write("\nEnter keyword to search in title or category: ");
            string keyword = (Console.ReadLine() ?? "").Trim().ToLower();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                Console.WriteLine("Empty keyword. Press any key to continue...");
                Console.ReadKey();
                return;
            }

            var results = tasks
                .Where(t => t.Title.ToLower().Contains(keyword)
                            || t.Category.ToLower().Contains(keyword))
                .ToList();

            if (results.Count == 0)
            {
                Console.WriteLine("No matching tasks found.");
            }
            else
            {
                Console.WriteLine("\nSearch Results:");
                Console.WriteLine(
                    "{0,-22} {1,-10} {2,-8} {3,-12} {4,-8} {5,-12} {6,-8} {7,-8}",
                    "Title", "Category", "Priority",
                    "Start Date", "Start", "End Date", "End", "Status");

                Console.WriteLine(
                    "{0,-22} {1,-10} {2,-8} {3,-12} {4,-8} {5,-12} {6,-8} {7,-8}",
                    "----------------------", "----------", "--------",
                    "------------", "------", "------------", "------", "--------");

                var originalColor = Console.ForegroundColor;

                foreach (var t in results)
                {
                    string status = t.IsCompleted ? "Done" : "Pending";

                    Console.ForegroundColor = t.IsCompleted ? ConsoleColor.Green : ConsoleColor.White;

                    Console.WriteLine(
                        "{0,-22} {1,-10} {2,-8} {3,-12} {4,-8} {5,-12} {6,-8} {7,-8}",
                        Truncate(t.Title, 22),
                        Truncate(t.Category, 10),
                        t.Priority,
                        t.PlannedStart.ToString("dd-MM-yyyy"),
                        t.PlannedStart.ToString("HH:mm"),
                        t.PlannedEnd.ToString("dd-MM-yyyy"),
                        t.PlannedEnd.ToString("HH:mm"),
                        status);
                }

                Console.ForegroundColor = originalColor;
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        // ---------------- SORT MODE ----------------

        static void ChangeSortMode()
        {
            Console.WriteLine("\nSort by:");
            Console.WriteLine("1. Start time (earliest first)");
            Console.WriteLine("2. Priority (High → Low, then time)");
            Console.Write("Choose (1 or 2): ");

            string input = Console.ReadLine() ?? "";

            currentSortMode = input == "2" ? SortMode.ByPriority : SortMode.ByStartTime;
            SortTasks();
            SaveTasks();

            Console.WriteLine("Sort mode changed to: {0}", currentSortMode);
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }

        static void SortTasks()
        {
            if (currentSortMode == SortMode.ByStartTime)
            {
                tasks.Sort((a, b) => a.PlannedStart.CompareTo(b.PlannedStart));
            }
            else // ByPriority
            {
                tasks.Sort((a, b) =>
                {
                    int pri = b.Priority.CompareTo(a.Priority); // High first
                    if (pri != 0) return pri;
                    return a.PlannedStart.CompareTo(b.PlannedStart); // earlier first
                });
            }
        }

        // ---------------- LOAD / SAVE ----------------

        static void LoadTasks()
        {
            if (!File.Exists(filePath))
                return;

            try
            {
                string json = File.ReadAllText(filePath);
                if (string.IsNullOrWhiteSpace(json))
                    return;

                var loaded = JsonSerializer.Deserialize<List<TodoTask>>(json);
                if (loaded != null)
                {
                    tasks.Clear();
                    tasks.AddRange(loaded);
                }
            }
            catch
            {
                // If tasks.json is corrupted, ignore and start fresh
            }
        }

        static void SaveTasks()
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(tasks, options);
            File.WriteAllText(filePath, json);
        }
    }
}