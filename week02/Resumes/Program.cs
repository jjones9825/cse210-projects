using System;

class Program
{
    static void Main(string[] args)
    {
        Job job1 = new Job();
        Job job2 = new Job();

        Resume myResume = new Resume();

        job1._jobTitle = "Software Engineer";
        job1._company = "MicroSoft";
        job1._startYear = 2019;
        job1._endYear = 2022;

        job2._company = "Apple";
        job2._jobTitle = "Manager";
        job2._startYear = 2022;
        job2._endYear = 2026;

        job1.DisplayJob();
        job2.DisplayJob();

        myResume._name = "Julie Jones";

        myResume._jobs.Add(job1);
        myResume._jobs.Add(job2);

        myResume.DisplayResume();
    }
}