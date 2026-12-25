using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace cSharp2022.Models
{
    public class Recordis
    {
        [Key] public int RecordisId { get; set; }

        [Required]
        [Display(Name = "Title")]
        [MinLength(2, ErrorMessage = "minimum length 2 chars!")]
        public string Title { get; set; }

        [Required]
        [Display(Name = "Desc")]
        [MinLength(2, ErrorMessage = "minimum length 2 chars!")]
        public string Desc { get; set; }

        [Required]
        [Display(Name = "Length")]
        [MinLength(2, ErrorMessage = "minimum length 2 chars!")]
        public string Length { get; set; }

        [Required]
        [Display(Name = "Artist", Prompt = "Armasconi")]
        [MinLength(1, ErrorMessage = "Artist name required")]
        public string Artist { get; set; }

        public string FileName { get; set; }
        public string MediaFilePath { get; set; }
        public List<Connect> Gears { get; set; } //nav props
        public List<Comment> Comments { get; set; }
        public List<Aversion> Aversions { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}