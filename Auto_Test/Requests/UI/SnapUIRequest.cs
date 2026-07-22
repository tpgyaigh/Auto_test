using System;
using MediatR;
using System.Drawing;
using System.Collections.Immutable;
using Auto_Test.Services;
namespace Auto_Test.Requests.UI
{
    public class SnapUIRequest : IRequest<SnapUIResponse>
    {
        public int MouseX { get; set; }
        public int MouseY { get; set; }
        public bool IsCaptureMode { get; set; }
        public JobType? StepType { get; set; }
        public SaveFile NowWindow { get; set; }
        public bool IsNgSnap { get; set; }
        public string NowLabel { get; set; }
        public string WindowTitle { get; set; }
        public string ControlName { get; set; }
        public string ControlMousePositionColor { get; set; }
    }
    public class SnapUIResponse
    {
        public bool Success { get; set; }
        public string WindowTitle { get; set; }
        public string WindowImageBase64 { get; set; }
        public string ControlImageBase64 { get; set; }
        public string Message { get; set; }
        public SaveFile NowWindow { get; set; }
        public string ControlName { get; set; }
        public string ControlMousePositionColor { get; set; }
    }
}
