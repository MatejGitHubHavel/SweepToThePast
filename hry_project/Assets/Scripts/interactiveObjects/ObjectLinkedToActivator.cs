using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class ObjectLinkedToActivator : WithSavableLoadableState
{
    // Start is called before the first frame update
    abstract public void Activate(int par);
    abstract public void Deactivate(int par);
}
