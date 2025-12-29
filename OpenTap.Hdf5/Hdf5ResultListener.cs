using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using HDF.PInvoke;
using OpenTap.Hdf5.Extensions;

namespace OpenTap.Hdf5;

[Display("Hdf5", Description: "Insert a description here", Group: "Database")]
public class Hdf5ResultListener : ResultListener
{
    private H5File? _file = null;
    private readonly Dictionary<Guid, H5Group> _groupsByRunId = new();
    
    [Display("File path", "The file path of the HDF5 file.", Order: 0)]
    [FilePath(FilePathAttribute.BehaviorChoice.Save)]
    public string FilePath { get; set; } = "Results/Results.hdf5";
    
    public Hdf5ResultListener()
    {
        Name = "HDF5";
    }

    public override void Open()
    {
        base.Open();
        _file = new H5File(FilePath);
    }

    public override void Close()
    {
        base.Close();
        _file?.Dispose();
    }

    public override void OnTestPlanRunStart(TestPlanRun planRun)
    {
        base.OnTestPlanRunStart(planRun);
        H5Group group = new H5Group(_file!, planRun.Id.ToString());
        _groupsByRunId.Add(planRun.Id, group);
    }

    public override void OnTestPlanRunCompleted(TestPlanRun planRun, Stream logStream)
    {
        base.OnTestPlanRunCompleted(planRun, logStream);
        H5Group group = _groupsByRunId[planRun.Id];
        group.SetAttributes(planRun.Parameters.ToStrDictionary());
        group.Dispose();
        _groupsByRunId.Remove(planRun.Id);
    }
    
    public override void OnTestStepRunStart(TestStepRun stepRun)
    {
        base.OnTestStepRunStart(stepRun);
        H5Group group = new H5Group(_groupsByRunId[stepRun.Parent], stepRun.Id.ToString());
        _groupsByRunId.Add(stepRun.Id, group);
    }

    public override void OnTestStepRunCompleted(TestStepRun stepRun)
    {
        base.OnTestStepRunCompleted(stepRun);
        H5Group group = _groupsByRunId[stepRun.Id];
        group.SetAttributes(stepRun.Parameters.ToStrDictionary());
        group.Dispose();
        _groupsByRunId.Remove(stepRun.Id);
    }

    public override void OnResultPublished(Guid stepRunId, ResultTable result)
    {
        base.OnResultPublished(stepRunId, result);
        H5Group parentLocation = _groupsByRunId[stepRunId];
        parentLocation.AddColumns(result.Name, result.Columns.Select(c => c.Data).ToArray());
    }
}