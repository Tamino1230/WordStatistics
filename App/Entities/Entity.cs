using System;
using System.Collections.Generic;
using System.Text;

namespace App.Entities;
public abstract class Entity
{
    private Guid _id;
    private DateTimeOffset _changedAtUtc;

    public abstract string Describe();
}
