using UnityEditor;

using UnityEngine;

class BoneConnectionDrawer : MonoBehaviour
{
	public Transform parent;

	void OnDrawGizmosSelected()
	{
		if (!Selection.Contains(this.gameObject))
			return;
		
		// Selected: the line to the parent and the joint, in blue
		Gizmos.color = Color.blue;
		if (parent != null)
		{
			Gizmos.DrawLine(transform.position, parent.position);
		}
		Gizmos.DrawSphere(transform.position, 0.01f);
	}


	void OnDrawGizmos()
	{
		if (Selection.Contains(this.gameObject))
			return;

		// Not selected: the same in yellow
		Gizmos.color = Color.yellow;
		if (parent != null)
		{
			Gizmos.DrawLine(transform.position, parent.position);
		}
		Gizmos.DrawSphere(transform.position, 0.01f);
	}
}