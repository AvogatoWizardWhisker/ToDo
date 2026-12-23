using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using ToDo.Core.Models;

// ToDo.Core has no WinRT tooling, so generate the interop code here
[assembly: WinRT.GeneratedWinRTExposedExternalType(typeof(ObservableCollection<TaskItem>))]