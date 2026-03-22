using System;

namespace Account_Service.Models.Dtos
{
    public class CommonResponse<T>: ICommonResponse<T>, IDisposable
    {
        private bool disposedValue;
        public string Status { get; set; }
        public string Message { get; set; }
        public int TotalCount { get; set; }
        public T Model { get; set; }
        public void Dispose()
        {
            DisposeManual(disposing: true);
            GC.SuppressFinalize(this);
        }
        protected virtual void DisposeManual(bool disposing)
        {
            if (!disposedValue)
            {
                disposedValue = true;
            }
        }
    }
}
