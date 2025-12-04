CREATE TABLE Status (
    Id INT PRIMARY KEY AUTO_INCREMENT NOT NULL,
    Designation VARCHAR(20) NOT NULL
);

CREATE TABLE AverageAdjustRequest (
    Id INT PRIMARY KEY AUTO_INCREMENT NOT NULL,
    StatusId INT NOT NULL,
    SubjectAttendanceId INT NOT NULL,
    AdjustedAverage DOUBLE NOT NULL,

    FOREIGN KEY (StatusId) REFERENCES `Status`(Id),
    FOREIGN KEY (SubjectAttendanceId) REFERENCES SubjectAttendance(Id)
);

CREATE TABLE GradeAdjustRequest (
    Id INT PRIMARY KEY AUTO_INCREMENT NOT NULL,
    StatusId INT NOT NULL,
    SubjectAttendanceId INT NOT NULL,
    GradeId INT NOT NULL,
    
    FOREIGN KEY (StatusId) REFERENCES `Status`(Id),
    FOREIGN KEY (SubjectAttendanceId) REFERENCES SubjectAttendance(Id),
    FOREIGN KEY (GradeId) REFERENCES Grade(Id)
);