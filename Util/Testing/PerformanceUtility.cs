

namespace EmployeeHierarchy.Util.Testing {
    public static class PerformanceUtility {

        public static TimeSpan MeasureDuration(Action action) {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            action();
            sw.Stop();
            return sw.Elapsed;
        }

    }
}
