# Activity 1: Student Grade Evaluation System | C# Console Application

> **Name:** **Monterey, Reine Arabelle L.**
> * **Section:**  BSCS 3-2 
> * **Project Name:** `StudentGradeEvaluator`

--------------

## How to Open and Run the Project
1. Extract the `.zip` archive to a local folder.
2. Open **Visual Studio** and select *Open a project or solution*.
3. Within the folder, open `StudentgradeEvaluator.slnx` (or `StudentGradeEvaluator.csproj`).
4. Build and run the console application.

---------------

## Testing Evidence
| Case | Input | Expected Result | Actual Result | Screenshot| 
|:---|:---|:---|:---|:---|
|**1. Valid grades**| **Enter student's full name:**  Lualhati Bautista<br>**Enter Quiz grade:** 90<br>**Enter Midterm Examination grade:** 92<br>**Enter Final Examination grade:** 95 | **Student:** Lualhati Bautista<br>**Final Grade:** 92.60<br>**Academic Standing:** Excellent<br>**Status:** PASSED | **Student:** Lualhati Bautista<br>**Final Grade:** 92.60<br> **Academic Standing:** Excellent<br> **Status:** PASSED | ![Case 1 - Valid Grades](Screenshots/sge-1_validGrades.png) |
|**2. Final Grade of 75.00**| **Enter student's full name:**  Caroline Hau <br>**Enter Quiz grade:** 65<br>**Enter Midterm Examination grade:** 77<br>**Enter Final Examination grade:** 81 | **Student:** Caroline Hau<br>**Final Grade:** 75.00<br>**Academic Standing:** Satisfactory<br>**Status:** PASSED | **Student:** Caroline Hau<br>**Final Grade:** 75.00<br> **Academic Standing:** Satisfactory<br> **Status:** PASSED | ![Case 2 - Final Grade: 75](Screenshots/sge-2_finalGrade75.png) |
|**3. Invalid Grade (ABC / 101)**| **Enter student's full name:**  Yvette Tan <br>**Enter Quiz grade:** 92<br>**Enter Midterm Examination grade:** 87<br>**Enter Final Examination grade:** 800 Rejects out-of-range/non-numeric grades with a prompt to enter a valid grade (`0–100`) and re-prompts until valid inputs are entered | *Invalid grade input. Only accepts numbers 0-100. Please try again.* | *Invalid grade input. Only accepts numbers 0-100. Please try again.* | ![Case 3 - Invalid Grade](Screenshots/sge-3_invalidGrade.png) |
| **3.1. Invalid Grade** - Valid Input | **Enter student's full name:** Yvette Tan<br>**Enter Quiz grade:** 92<br>**Enter Midterm Examination grade:** 87 <br>**Enter Final Examination grade:** 88 | **Student:** Yvette Tan<br>**Final Grade:** 88.90 <br>**Standing:** Very Good<br>**Status:** PASSED | **Student:** Yvette Tan<br>**Final Grade:** 88.90<br>**Standing:** Very Good<br>**Status:** PASSED | ![Case 4 - Invalid Grade: valid input](Screenshots/sge-3-1.png) |
