//using BLL.DTO;
//using DAL.Domain;
//using DAL.UnitOfWork;

//namespace BLL.Services;

//public interface ITaskService
//{
//    Task<User> UpdateAsync(User user);
//}

//public class TaskService : ITaskService
//{
//    private readonly IUnitOfWork _uow;

//    public TaskService(IUnitOfWork uow)
//    {
//        _uow = uow;
//    }

//    public async Task<DAL.Domain.Task?> UpdateAsync(int taskId, UpdateTaskDto dto)
//    {
//        var task = await _uow.TaskRepository.GetById(taskId);
//        if (task == null) return null;

//        if (!string.IsNullOrEmpty(dto.Title))
//            task.Title = dto.Title;

//        if (!string.IsNullOrEmpty(dto.Description))
//            task.Description = dto.Description;

//        if (!string.IsNullOrEmpty(dto.Status))
//            task.Status = dto.Status;

//        if (dto.DueDate.HasValue)
//            task.DueDate = dto.DueDate.Value;

//        if (dto.AssignedToUserId.HasValue)
//            task.AssignedToUserId = dto.AssignedToUserId.Value;

//        _uow.TaskRepository.Update(task);
//        await _uow.CompleteAsync();

//        return task;
//    }
//}
