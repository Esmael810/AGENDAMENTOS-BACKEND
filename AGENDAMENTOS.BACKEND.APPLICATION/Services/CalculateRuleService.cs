using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.CalculeteRules;

namespace AGENDAMENTOS.BACKEND.APPLICATION.Services
{
    public class CalculateRuleService : ICalculateRuleService
    {
        private readonly CreateCalculateRuleUseCase _createUseCase;
        private readonly GetAllCalculateRuleUseCase _getAllUseCase;
        private readonly GetCalculateRuleByIdUseCase _getByIdUseCase;
        private readonly UpdateCalculateRuleUseCase _updateUseCase;

        public CalculateRuleService(CreateCalculateRuleUseCase createUseCase, GetAllCalculateRuleUseCase getAllUseCase, GetCalculateRuleByIdUseCase getByIdUseCase, UpdateCalculateRuleUseCase updateUseCase)
        {
            _createUseCase = createUseCase;
            _getAllUseCase = getAllUseCase;
            _getByIdUseCase = getByIdUseCase;
            _updateUseCase = updateUseCase;
        }
        public Task<CalculateRuleResponseDTO> CreateAsync(CreateCalculeteRuleDTO createCalculeteRuleDTO)
        {
            return _createUseCase.ExecuteAsync(createCalculeteRuleDTO);
        }
        public Task<IEnumerable<CalculateRuleResponseDTO>> GetAllAsync()
        {
            return _getAllUseCase.GetAllAsync();
        }

        public Task<CalculateRuleResponseDTO> GetByIdAsync(int id)
        {
            return _getByIdUseCase.GetByIdAsync(id);
        }

        public Task<CalculateRuleResponseDTO> UpdateAsync(UpdateCalculateRuleDTO updateCalculateRuleDTO)
        {
            return _updateUseCase.UpdateAsync(updateCalculateRuleDTO);
        }



    }
}