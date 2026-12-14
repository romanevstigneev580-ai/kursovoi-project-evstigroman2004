namespace SchoolPosechenieAPI.Responses;

public record LessonResponse(
    int LessonsId,
    DateOnly LessonsDate,
    TimeOnly  LessonsStartTime,
    string SubjectsTitle,
    string ClassesName,
    int ClassesId  
);