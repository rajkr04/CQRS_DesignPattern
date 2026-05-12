using CQRSAndMediatRDemo.Model;
using MediatR;
namespace CQRSAndMediatRDemo.Queries
{
    public class GetStudentListQuery : IRequest<List<StudentDetails>>
    {
    }
}
