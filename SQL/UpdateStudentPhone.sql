

-- Option 1: Update existing student record with phone number
UPDATE Students
SET Phone = '28882552'
WHERE Email = 'student@example.com';

-- Option 2: If you want to check which students exist first
SELECT Id, StudentNumber, FirstName, LastName, Email, Phone, EnrollmentDate
FROM Students
ORDER BY EnrollmentDate DESC;

-- Option 3: Update all test students' phone
UPDATE Students
SET Phone = '28882552'
WHERE FirstName IS NOT NULL;
