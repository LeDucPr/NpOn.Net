using System.ServiceModel;
using CommonDb.DbResults;
using CommonObject.CommonObjects;

namespace ITZoneService;

[ServiceContract]
public interface ICfService
{
    [OperationContract]
    Task<CommonResponse<INpOnWrapperResult>> TestC();
}
