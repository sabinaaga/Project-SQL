using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project2.Helpers.Enums
{
    public enum MenuOptions
    {
        EducationCreate=1,
        EducationGetAll,
        EducationGetById,
        EducationSearch,
        EducationUpdate,
        EducationDelete,
        EducationGetAllWithGroups,
        EducationSortWithCreatedDate,
        GroupCreate,
        GroupGetAll,
        GroupGetById,
        GroupSearch,
        GroupUpdate,
        GroupDelete,
        GroupFilterByEducationName,
        GroupGetAllWithEducationId,
        GroupSortWithCapacity,
        StudentCreate,
        StudentDelete,
        StudentGetAll,
        StudentGetAllWithGroupsAndEducations,
        StudentGetById,
        StudentSearch,
        StudentUpdate

    }
}
