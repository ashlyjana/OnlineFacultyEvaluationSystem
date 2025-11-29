using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OnlineFacultyEvaluationSystem.Models;
using System;
using System.Linq;
using TeachersEvaluationSystem.Data;

namespace OnlineFacultyEvaluationSystem.Data
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            // Grab DbContext from DI (CORRECT)
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

            // Exit if already seeded
            if (context.Subjects.Any() || context.Teachers.Any() || context.Questionnaires.Any())
                return;

            // 1. Seed Subjects
            var subjects = new Subject[]
            {
                new Subject { SubjectName = "Mathematics" },
                new Subject { SubjectName = "Science" },
                new Subject { SubjectName = "English" },
                new Subject { SubjectName = "History" }
            };
            context.Subjects.AddRange(subjects);
            context.SaveChanges();

            // 2. Seed Teachers
            var teachers = new Teacher[]
            {
                new Teacher { FullName = "John Doe", Department = "Math Dept", SubjectId = subjects[0].SubjectId },
                new Teacher { FullName = "Jane Smith", Department = "Science Dept", SubjectId = subjects[1].SubjectId },
                new Teacher { FullName = "Mary Johnson", Department = "English Dept", SubjectId = subjects[2].SubjectId },
                new Teacher { FullName = "Robert Brown", Department = "History Dept", SubjectId = subjects[3].SubjectId }
            };
            context.Teachers.AddRange(teachers);
            context.SaveChanges();

            // 3. Seed Questionnaires
            var questionnaires = new Questionnaire[]
            {
                new Questionnaire { Question = "The teacher explains concepts clearly." },
                new Questionnaire { Question = "The teacher is approachable and helpful." },
                new Questionnaire { Question = "The teacher provides timely feedback." },
                new Questionnaire { Question = "The teacher motivates students to learn." }
            };
            context.Questionnaires.AddRange(questionnaires);
            context.SaveChanges();

            // 4. Seed Evaluations
            var evaluations = new Evaluation[]
            {
                new Evaluation
                {
                    TeacherId = teachers[0].TeacherId,
                    SubjectId = subjects[0].SubjectId,
                    DateEvaluated = DateTime.Now
                },
                new Evaluation
                {
                    TeacherId = teachers[1].TeacherId,
                    SubjectId = subjects[1].SubjectId,
                    DateEvaluated = DateTime.Now
                }
            };
            context.Evaluations.AddRange(evaluations);
            context.SaveChanges();

            // 5. Seed EvaluationItems
            foreach (var evaluation in evaluations)
            {
                foreach (var question in questionnaires)
                {
                    context.EvaluationItems.Add(new EvaluationItem
                    {
                        EvaluationId = evaluation.Id,
                        QuestionnaireId = question.QuestionnaireId,
                        Rating = 4
                    });
                }
            }
            context.SaveChanges();
        }
    }
}
