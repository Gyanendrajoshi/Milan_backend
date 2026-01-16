
using Milan.API.Models.Domain;
using Milan.API.Models.DTOs;
using Milan.API.Repositories;

namespace Milan.API.Services
{
    public interface IInventoryService
    {
        Task<int> CreateIssueAsync(MaterialIssueDto dto);
        Task<IEnumerable<MaterialIssueDto>> GetIssuesAsync();
        Task<MaterialIssueDto?> GetIssueByIdAsync(int id);
        Task UpdateIssueAsync(MaterialIssueDto dto);
        Task DeleteIssueAsync(int id);

        Task<int> CreateReturnAsync(MaterialReturnDto dto);
        Task<IEnumerable<MaterialReturnDto>> GetReturnsAsync();
        Task<MaterialReturnDto?> GetReturnByIdAsync(int id);
        Task<decimal> GetReturnedQtyAsync(int issueId, int grnItemId);
        Task DeleteReturnAsync(int id);
    }

    public class InventoryService : IInventoryService
    {
        private readonly IInventoryRepository _repository;

        public InventoryService(IInventoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<int> CreateIssueAsync(MaterialIssueDto dto)
        {
            var issue = new MaterialIssue
            {
                IssueDate = dto.IssueDate,
                IssueType = dto.IssueType,
                JobId = dto.JobId,
                JobCardNo = dto.JobCardNo,
                Department = dto.Department,
                IssuedBy = dto.IssuedBy,
                Items = dto.Items.Select(i => new MaterialIssueItem
                {
                    GRNItemId = i.GRNItemId,
                    ItemCode = i.ItemCode,
                    ItemName = i.ItemName,
                    BatchNo = i.BatchNo,
                    IssuedQty = i.IssuedQty,
                    UOM = i.UOM,
                    RollWidth = i.RollWidth,
                    RollGSM = i.RollGSM,
                    Remark = i.Remark
                }).ToList()
            };

            return await _repository.CreateIssueAsync(issue);
        }

        public async Task<int> CreateReturnAsync(MaterialReturnDto dto)
        {
            var ret = new MaterialReturn
            {
                ReturnDate = dto.ReturnDate,
                IssueId = dto.IssueId,
                ReturnedBy = dto.ReturnedBy,
                Remarks = dto.Remarks,
                Items = dto.Items.Select(i => new MaterialReturnItem
                {
                    GRNItemId = i.GRNItemId,
                    ReturnedQty = i.ReturnedQty,
                    QualityStatus = i.QualityStatus,
                    ReturnReason = i.ReturnReason,
                    Remark = i.Remark
                }).ToList()
            };

            return await _repository.CreateReturnAsync(ret);
        }

        public async Task<IEnumerable<MaterialIssueDto>> GetIssuesAsync()
        {
            var issues = await _repository.GetIssuesAsync();
            return issues.Select(i => new MaterialIssueDto
            {
                Id = i.Id,
                IssueNumber = $"MI{i.Id:D5}",
                IssueDate = i.IssueDate,
                IssueType = i.IssueType,
                JobId = i.JobId,
                JobCardNo = i.JobCardNo,
                Department = i.Department,
                IssuedBy = i.IssuedBy,
                Items = i.Items.Select(item => new MaterialIssueItemDto
                {
                    GRNItemId = item.GRNItemId,
                    ItemCode = item.ItemCode,
                    ItemName = item.ItemName,
                    BatchNo = item.BatchNo,
                    IssuedQty = item.IssuedQty,
                    UOM = item.UOM,
                    RollWidth = item.RollWidth,
                    RollGSM = item.RollGSM,
                    Remark = item.Remark
                }).ToList()
            }).ToList();
        }

        public async Task<MaterialIssueDto?> GetIssueByIdAsync(int id)
        {
            var issue = await _repository.GetIssueByIdAsync(id);
            if (issue == null) return null;

            return new MaterialIssueDto
            {
                Id = issue.Id,
                IssueNumber = $"MI{issue.Id:D5}",
                IssueDate = issue.IssueDate,
                IssueType = issue.IssueType,
                JobId = issue.JobId,
                JobCardNo = issue.JobCardNo,
                Department = issue.Department,
                IssuedBy = issue.IssuedBy,
                Items = issue.Items.Select(item => new MaterialIssueItemDto
                {
                    GRNItemId = item.GRNItemId,
                    ItemCode = item.ItemCode,
                    ItemName = item.ItemName,
                    BatchNo = item.BatchNo,
                    IssuedQty = item.IssuedQty,
                    UOM = item.UOM,
                    RollWidth = item.RollWidth,
                    RollGSM = item.RollGSM,
                    Remark = item.Remark
                }).ToList()
            };
        }

        public async Task UpdateIssueAsync(MaterialIssueDto dto)
        {
            var issue = new MaterialIssue
            {
                Id = dto.Id,
                IssueDate = dto.IssueDate,
                IssueType = dto.IssueType,
                JobId = dto.JobId,
                JobCardNo = dto.JobCardNo,
                Department = dto.Department,
                IssuedBy = dto.IssuedBy,
                Items = dto.Items.Select(i => new MaterialIssueItem
                {
                    GRNItemId = i.GRNItemId,
                    ItemCode = i.ItemCode,
                    ItemName = i.ItemName,
                    BatchNo = i.BatchNo,
                    IssuedQty = i.IssuedQty,
                    UOM = i.UOM,
                    RollWidth = i.RollWidth,
                    RollGSM = i.RollGSM,
                    Remark = i.Remark
                }).ToList()
            };

            await _repository.UpdateIssueAsync(issue);
        }

        public async Task DeleteIssueAsync(int id)
        {
            await _repository.DeleteIssueAsync(id);
        }

        public async Task<IEnumerable<MaterialReturnDto>> GetReturnsAsync()
        {
            var returns = await _repository.GetReturnsAsync();
            return returns.Select(r => new MaterialReturnDto
            {
                Id = r.Id,
                ReturnDate = r.ReturnDate,
                IssueId = r.IssueId,
                ReturnedBy = r.ReturnedBy,
                Remarks = r.Remarks,
                IssueDate = r.IssueDate,
                JobCardNo = r.JobCardNo,
                Department = r.Department,
                Items = r.Items.Select(item => new MaterialReturnItemDto
                {
                    GRNItemId = item.GRNItemId,
                    ReturnedQty = item.ReturnedQty,
                    QualityStatus = item.QualityStatus,
                    ReturnReason = item.ReturnReason,
                    Remark = item.Remark,
                    ItemCode = item.ItemCode,
                    ItemName = item.ItemName,
                    BatchNo = item.BatchNo,
                    IssuedQty = item.IssuedQty,
                    UOM = item.UOM,
                    RollWidth = item.RollWidth,
                    RollGSM = item.RollGSM
                }).ToList()
            }).ToList();
        }

        public async Task<MaterialReturnDto?> GetReturnByIdAsync(int id)
        {
            var materialReturn = await _repository.GetReturnByIdAsync(id);
            if (materialReturn == null) return null;

            return new MaterialReturnDto
            {
                Id = materialReturn.Id,
                ReturnDate = materialReturn.ReturnDate,
                IssueId = materialReturn.IssueId,
                ReturnedBy = materialReturn.ReturnedBy,
                Remarks = materialReturn.Remarks,
                IssueDate = materialReturn.IssueDate,
                JobCardNo = materialReturn.JobCardNo,
                Department = materialReturn.Department,
                Items = materialReturn.Items.Select(item => new MaterialReturnItemDto
                {
                    GRNItemId = item.GRNItemId,
                    ReturnedQty = item.ReturnedQty,
                    QualityStatus = item.QualityStatus,
                    ReturnReason = item.ReturnReason,
                    Remark = item.Remark,
                    ItemCode = item.ItemCode,
                    ItemName = item.ItemName,
                    BatchNo = item.BatchNo,
                    IssuedQty = item.IssuedQty,
                    UOM = item.UOM,
                    RollWidth = item.RollWidth,
                    RollGSM = item.RollGSM
                }).ToList()
            };
        }

        public async Task<decimal> GetReturnedQtyAsync(int issueId, int grnItemId)
        {
            return await _repository.GetReturnedQtyAsync(issueId, grnItemId);
        }

        public async Task DeleteReturnAsync(int id)
        {
            await _repository.DeleteReturnAsync(id);
        }
    }
}
