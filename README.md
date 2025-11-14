
# Premium Calculator API (No EF Core / In‑Memory)

## 📘 Overview
This API provides backend logic for a Life Premium Calculator using **in-memory data only**.  


---

## 🚀 Running the API

### 1. Install dependencies
```
dotnet restore
```

### 2. Run API
Using Visual Studio → Run IIS Express  
Or via CLI:
```
dotnet run --project PremiumCalculator.Api
```

API base URL:
```
https://localhost:44320
```

Swagger (in Development):
```
https://localhost:44320/swagger
```

---

## 📂 Structure
```
PremiumCalculator.Api
 ├── Controllers
 │     ├── OccupationsController.cs
 │     └── PremiumController.cs
 ├── Domain/Services
 ├── Models
 ├── Program.cs
 └── appsettings.json
```

---

## 🧮 Premium Calculation
```
MonthlyPremium = ((DeathSumInsured × RatingFactor × Age) / 1000) × 12
```

Age Rules:
- Use AgeNextBirthday if provided  
- Otherwise compute from DateOfBirth

---

## 📌 Endpoints

### ✔ GET /api/occupations
Returns list of:
- code  
- name  
- rating  
- factor  

### ✔ POST /api/premium/calculate
Example:
```json
{
  "name": "Nikhil",
  "ageNextBirthday": 35,
  "occupationCode": "DOCTOR",
  "deathSumInsured": 500000
}
```

Response:
```json
{
  "monthlyPremium": 23100,
  "ageUsed": 35,
  "occupation": "Doctor",
  "ratingFactor": 1.1,
  "formula": "((500000 * 1.1 * 35) / 1000) * 12"
}
```

---

## 📝 Assumptions
- Stateless API  
- In-memory occupation & rating data  
- No authentication  
- Angular uses proxy to reach API  

