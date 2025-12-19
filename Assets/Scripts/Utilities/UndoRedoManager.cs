using UnityEngine;
using Treshhold.DataStrucures;

interface ICommand
{
    void Execute();
    void Undo();
}

class UndoRedoManager
{
    private TStack<ICommand> _undoStack = new TStack<ICommand>();
    private TStack<ICommand> _redoStack = new TStack<ICommand>();


    //this is analoguous to a save functionality
    public void ExecuteCommand(ICommand command)
    {
        command.Execute();
        _undoStack.Push(command);
        _redoStack.Clear();
    }

    public void Undo()
    {
        if (_undoStack.Count > 0)
        {
            ICommand command = _undoStack.Pop();
            command.Undo();
            _redoStack.Push(command);
        }
    }

    public void Redo()
    {
        if (_redoStack.Count > 0)
        {
            ICommand command = _redoStack.Pop();
            command.Execute();
            _undoStack.Push(command);
        }
    }
}

