using System;
using System.ComponentModel.DataAnnotations;

namespace cSharp2022.Models
{
    public class ConfirmDeleteViewModel
    {
        public string ModalId { get; set; } = "";
        public string Message { get; set; } = "";
        public string DeleteAction { get; set; } = "";
        public int ItemId { get; set; }
    }
}