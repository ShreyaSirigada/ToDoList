# 📝 C# Console Smart To-Do Scheduler  
A productivity-focused **C#/.NET console application** demonstrating clean architecture, time-based task scheduling, JSON data persistence, and real-world problem solving.

This project showcases my ability to design structured systems, handle edge cases, and build practical features around time management and automation.

---

## 🔥 Why This Project Matters

This is not just a to-do app.  
It implements **smart scheduling logic**, automatic time adjustments, and detailed task analytics — demonstrating:

- ✅ Strong C# fundamentals  
- ✅ Real-world problem solving  
- ✅ Clean and maintainable code  
- ✅ Practical use of JSON serialization  
- ✅ Designing user-centric console workflows  
- ✅ Ability to handle time, dates, delays & scheduling logic  

The project highlights my capability to build complete, functional software independently.

---

## 🚀 Key Features (Built End-to-End)

### **📌 Smart Time Scheduling**
- Set **start time**, **duration**, **priority**, and **category**
- Automatic calculation of **end time**
- If a task is completed late → all future tasks automatically shift  
- If completed early → buffer time is maintained

### **📊 Analytics & Productivity Metrics**
- Total tasks  
- Completed vs pending  
- Overdue tasks  
- On-time completion percentage  
- Clear visual summary

### **🎯 Task Controls**
- Add tasks  
- Mark tasks as completed  
- Delete tasks  
- Search by category/title  
- Sort by **priority** or **start time**

### **🎨 Clean Console UI**
- Properly aligned tabular output  
- Color-coded for better readability  
- Easy menu navigation

### **💾 Persistent Storage**
- All tasks stored in **tasks.json**  
- Auto-loaded on startup  
- Zero data loss

---

## 🛠 Technologies & Skills Demonstrated

### **Languages & Tools**
- C#
- .NET Console Applications
- Visual Studio 2022/2025

### **Core Concepts**
- Object-Oriented Programming (OOP)
- DateTime & TimeSpan API
- JSON Serialization (`System.Text.Json`)
- File I/O
- Exception handling
- Sorting, searching, and filtering logic
- Console UI and formatting

This project demonstrates my ability to build:
- Production-ready console programs  
- Maintainable and modular codebases  
- Real-world time-based scheduling features  

---

## 📂 Project Structure
```
│-- Program.cs
│-- tasks.json (auto-generated)
│-- README.md
```
---

---

## ▶ How to Run the Project

1. Clone the repository:
   ```bash
   git clone https://github.com/YourName/YourRepo.git
2. Open in Visual Studio
3. Run -> CTRL+F5

No external dependencies required.

---

## 📸 Sample Output
```
No  Title                 Category   Priority Start Date   Start  End Date     End    Status   Time Info
--- -------------------- ---------- -------- ------------  ------ ------------ ------ -------- ------------------
 1  Project Submission    Personal   High     20-11-2025    06:30 20-11-2025    07:30  Done     35 min early
 2  Web Hosting           Personal   Medium   20-11-2025    07:30 20-11-2025    08:30  Pending  3567 min left
 3  Assignment            General    High     20-11-2025    18:03 20-11-2025    19:03  Pending  Late +49 min
```
---

## 💡 Future Enhancements (Planned)
```
I intend to add/more features to be added:
  * Notification or alert system
  * Export tasks to CSV
  * UI version (WinForms/WPF)
  * Pomodoro timer integration
```

---

## Thank you for reviewing my project! 🚀
