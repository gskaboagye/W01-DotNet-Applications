# W01 Assignment Notes

## Part 1 – ASP.NET Core Web API

### Additional Pizza Record

The Pizza API was modified by adding an additional pizza record.

| Id | Name | Gluten Free |
|----|------|-------------|
| 4 | BBQ Chicken | False |

---

## CRUD Verification

| Method | Endpoint | Status Code |
|---------|----------|-------------|
| GET | /Pizza | 200 OK |
| GET | /Pizza/{id} | 200 OK |
| POST | /Pizza | 201 Created |
| PUT | /Pizza/{id} | 204 No Content |
| DELETE | /Pizza/{id} | 204 No Content |

---

## Part 2 – Sales Summary Function

The File Directory application was extended with a function that generates a Sales Summary Report using StringBuilder.

The report:

- Reads all sales files
- Calculates each file total
- Calculates the grand total
- Formats currency using ToString("C")
- Saves the report to SalesSummaryReport.txt

```
Sales Summary
----------------------------
Total Sales: $16,177.75

Details:
January.txt: $4,301.45
February.txt: $5,380.50
March.txt: $6,495.80
```