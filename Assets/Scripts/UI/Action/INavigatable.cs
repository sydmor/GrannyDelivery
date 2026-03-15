// Contributor: Michael Klein

using UnityEngine;

public interface INavigatable : ISubmittable
{
    void OnNavigate(Vector2 direction);
}

