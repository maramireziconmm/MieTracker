using System.Text.Json;
using IconMM.Transit.MieTracker.Domain.Application.CvRelation;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Domain.QueryService;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Application.CvRelations;

public class CalculateCvRelationsByLineUseCase : ICalculateCvRelationsByLineUseCase
{
    private readonly ICvRelationQueryService _cvRelationQueryService;
    private readonly ILogger<CalculateCvRelationsByLineUseCase> _logger;

    public CalculateCvRelationsByLineUseCase(ICvRelationQueryService cvRelationQueryService,
        ILogger<CalculateCvRelationsByLineUseCase> logger)
    {
        _cvRelationQueryService = cvRelationQueryService;
        _logger = logger;
    }

    public async Task<List<CvRelationEntity>>
        ExecuteAsync(string line, Direction direction, string cvStart, string cvEnd)
    {
        /*
         * 1. Find cv relations by:
         *  - Line
         *  - Direction
         *  - CvStart
         *
         * 2. Get the first cv relation by "cvStart" and remove outlier data (avg max: 70 and sample_size min: 1)
         *
         * 3. Order data ascending
         *
         * 4. Get the first result
         *
         * 5. Then store the "to" CV and find it again using this algorithm
         *
         */

        var lastFromCv = cvStart;
        var lastCvMatched = false;
        var cvRelations = new List<CvRelationEntity>();

        /*
         * Data Example:
         *
         * cvStart = VMA7O
         * cvEnd = RGM1O
         */

        while (!lastCvMatched)
        {
            var entities = await _cvRelationQueryService.GetByLineDirAndFromCvAsync(line, direction, lastFromCv);

            var entitiesWithOutOutliers = entities
                .Where(x => x is { AvgDuration: <= 200, SampleSize: >= 1 })
                .OrderByDescending(x => x.SampleSize)
                .ToList();

            /*
             * {
                  "_id": {
                    "$oid": "68dd4e98484783ea86866dae"
                  },
                  "sample_size": 62,
                  "line": "3",
                  "dir": "Right",
                  "from": "VMA7O",
                  "to": "VM33O",
                  "avg_duration": 8
                }
             */
            var matchedEntity = entitiesWithOutOutliers.First();

            cvRelations.Add(matchedEntity);

            // If the entity is the last record that we need. Set the variable in "true" and exit the loop.
            // If RGM1O == VM33O
            if (cvEnd == matchedEntity.From)
            {
                lastCvMatched = true;
                continue;
            }

            // VMA7O   = VM33O
            lastFromCv = matchedEntity.To;

            _logger.LogInformation("Matched relation {CvStart} - {Time}s -> {CvEnd}",
                matchedEntity.From, matchedEntity.AvgDuration, matchedEntity.To);
        }

        // _logger.LogInformation(string.Join(" ", cvRelations.Select(x => $"{x.From} - {x.AvgDuration} ->")));

        _logger.LogInformation(string.Join(",\n", cvRelations.Select(x => JsonSerializer.Serialize(x,
            new JsonSerializerOptions
            {
                WriteIndented = true
            }))));

        return cvRelations;
    }
}