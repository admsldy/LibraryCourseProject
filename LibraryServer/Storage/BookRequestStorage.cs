using System.Collections.Generic;
using LibraryServer.Models;

namespace LibraryServer.Storage
{
    public static class BookRequestStorage
    {
        private static int currentId = 1;

        public static List<BookRequestModel> Requests { get; } = new List<BookRequestModel>();

        public static int GetNextId()
        {
            return currentId++;
        }
    }
}