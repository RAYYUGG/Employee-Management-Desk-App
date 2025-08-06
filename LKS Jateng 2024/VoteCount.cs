using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LKS_Jateng_2024
{
    internal class VoteCount
    {
        private readonly EsemkaVoteEntities database;
        private string candidateName;

        public VoteCount(EsemkaVoteEntities database)
        {
            this.database = database;
        }
        public (string CandidateName, int MostVotes, int TotalVotes) GetVotingResultsWithName(int votingHeaderId)
        {
            var mostData = database.VotingDetails
                .Where(f => f.VotingCandidate.VotingHeaderId == votingHeaderId)
                .GroupBy(f => f.VotedCandidateId)
                .Select(f => new { Voting = f.Key, Count = f.Count() })
                .OrderByDescending(f => f.Count)
                .FirstOrDefault();

            var totalVotes = database.VotingDetails
                .Where(f => f.VotingCandidate.VotingHeaderId == votingHeaderId)
                .Count();

            if (mostData == null) return ("No Candidate", 0, totalVotes);

            var candidatename = database.VotingCandidates.Where(f => f.Id == mostData.Voting).Select(f => f.Employee.Name).FirstOrDefault();

            return (candidatename ?? "Unknown", mostData.Count, totalVotes);
        }

    }
}
