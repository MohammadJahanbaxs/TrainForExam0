namespace Students;

public class StudentCalc
{
    public int StudentCounter(List<Student> students)
    {
        return students.Count;
    }

    public float StudentAverage(List<float> grades)
    {
        float average = 0;
        foreach (float grade in grades)
        {
            average += grade;
        }

        return average;
    }
}