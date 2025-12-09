USE SchulnetzDB;
SELECT t.FirstName, t.LastName, se.`Year`, s.Designation FROM SubjectExecution AS se
JOIN Teacher AS t ON se.TeacherId = t.Id
JOIN `Subject` AS s ON se.SubjectId = s.Id;