using UnityEngine;

public class PlaceBuilding : MonoBehaviour
{
    [SerializeField] private float placeAreaWidth;
    [SerializeField] private GameObject building;
    [SerializeField] private GameObject pillar;
    [SerializeField] private LayerMask mask;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Invoke("PlaceObj", 0.1f);
    }

    private void PlaceObj()
    {
        Vector2 rCastPos = new Vector2(this.transform.position.x + Random.Range(-placeAreaWidth, placeAreaWidth), this.transform.position.y);
        RaycastHit2D hit = Physics2D.Raycast(rCastPos, -transform.up, 100, mask);
        if(hit)
        {
            GameObject obj = Instantiate(building, hit.point, Quaternion.LookRotation(hit.normal));
            GameObject pil = Instantiate(pillar, hit.point, Quaternion.identity);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawLine(this.transform.position, new Vector3(this.transform.position.x - placeAreaWidth, this.transform.position.y, this.transform.position.z));
        Gizmos.DrawLine(this.transform.position, new Vector3(this.transform.position.x + placeAreaWidth, this.transform.position.y, this.transform.position.z));
    }
}
