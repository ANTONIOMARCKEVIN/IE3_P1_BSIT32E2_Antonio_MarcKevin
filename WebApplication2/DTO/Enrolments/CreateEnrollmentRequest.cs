using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using IE3_P1.Data;

namespace IE3_P1.DTO.Enrolments
{
    public class CreateEnrollmentRequest
    {
        // No StudentId: on create the student does not exist yet.
        // The enrolment creates the Student from these details.

        /// <summary>Name of the not-yet-existing student to create in this enrolment.</summary>
        [Required]
        public string Name { get; set; } = default!;

        /// <summary>Email of the not-yet-existing student to create in this enrolment.</summary>
        [Required]
        [EmailAddress]
        public string Email { get; set; } = default!;

        /// <summary>Gender of the student (Male / Female / DoNotSpecify).</summary>
        public Gender Gender { get; set; }

        [Required]
        public int CourseId { get; set; }

        [Required]
        public DateTime EnrollDate { get; set; }

        /// <summary>Existing Subject ids to add to this single enrolled student. Optional.</summary>
        public List<int> SubjectIds { get; set; } = new List<int>();
    }
}