using System;

namespace Account_Service.Models.Dtos
{
    public interface ICommonResponse<T>: IResponse,IDisposable
    {
        T Model { get; set; }
    }
}
