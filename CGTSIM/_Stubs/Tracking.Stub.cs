using System;

namespace Tracking
{
  // Minimal stub to satisfy compile-time references.
  public class ErrorTracker
  {
    // Used like: ErrorTracker.Action.Clear / ErrorTracker.Action.Set
    public enum Action
    {
      Clear = 0,
      Set   = 1
    }

    // --- Instance overloads (legacy code often uses an instance) ---
    public ErrorTracker ValidationError(string message) { return this; }
    public ErrorTracker ValidationError(Exception ex)   { return this; }

    // The important ones: first arg is Action (your current build errors)
    public ErrorTracker ValidationError(Action action, string message) { return this; }
    public ErrorTracker ValidationError(Action action, Exception ex)   { return this; }

    // Sometimes action is passed alone
    public ErrorTracker ValidationError(Action action) { return this; }

    // Sometimes "action" comes as object (old code / reflection / weird overload resolution)
    public ErrorTracker ValidationError(object action, string message) { return this; }
    public ErrorTracker ValidationError(object action, Exception ex)   { return this; }
    public ErrorTracker ValidationError(object action)                { return this; }
  }
}
