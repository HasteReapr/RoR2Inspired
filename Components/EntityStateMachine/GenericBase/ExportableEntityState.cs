using Godot;
using System;
using SkillStates;

[GlobalClass]
public partial class ExportableEntityState : Node
{
    private Type _stateType;

    [Export]
    private string _typeName;

    public string typeName
    {
        get
        {
            return _typeName;
        }
        private set
        {
            stateType = Type.GetType(value);
        }
    }

    public Type stateType
    {
        get
        {
            if (_stateType == null)
            {
                CacheStateType();
                return _stateType;
            }
            return _stateType;
        }
        set
        {
            _typeName = ((value != null && value.IsSubclassOf(typeof(EntityState))) ? value.AssemblyQualifiedName : "");
        }
    }

    public ExportableEntityState()
    {
        CacheStateType();
    }

    public ExportableEntityState(string typeName)
    {
        _typeName = "";
        _stateType = null;
        this.typeName = typeName;
    }

    public ExportableEntityState(Type stateType)
    {
        _typeName = "";
        _stateType = null;
        this.stateType = stateType;
    }

    private void CacheStateType()
    {
        if (_typeName != null)
        {
            Type type = Type.GetType(_typeName);
            _stateType = ((type != null && type.IsSubclassOf(typeof(EntityState))) ? type : null);
        }
    }
}

public struct SerializableEntityState
{
    private Type _stateType;

    [Export]
    private string _typeName;

    public string typeName
    {
        get
        {
            return _typeName;
        }
        private set
        {
            stateType = Type.GetType(value);
        }
    }

    public Type stateType
    {
        get
        {
            if (_stateType == null)
            {
                CacheStateType();
                return _stateType;
            }
            return _stateType;
        }
        set
        {
            _typeName = ((value != null && value.IsSubclassOf(typeof(EntityState))) ? value.AssemblyQualifiedName : "");
        }
    }

    public SerializableEntityState(string typeName)
    {
        _typeName = "";
        _stateType = null;
        this.typeName = typeName;
    }

    public SerializableEntityState(Type stateType)
    {
        _typeName = "";
        _stateType = null;
        this.stateType = stateType;
    }

    private void CacheStateType()
    {
        if (_typeName != null)
        {
            Type type = Type.GetType(_typeName);
            _stateType = ((type != null && type.IsSubclassOf(typeof(EntityState))) ? type : null);
        }
    }
}