using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.UI;
using Debug = UnityEngine.Debug;


namespace InterestPoints {

	public class BakerNonOpt : MonoBehaviour {
		
       
        
        	#region Variables
        
        	[SerializeField] private InterestPointsFactory factory;
        	[SerializeField] private Vector2Int bakeSize = new Vector2Int(100, 100);
        	[Space] [SerializeField] private Button bake1;
        	[SerializeField] private Button bake5;
        	[SerializeField] private Button bake10;
        	[SerializeField] private Button bake20;
        	[SerializeField] private Button bake50;
        	[SerializeField] private Button bake100;
        
        	public static readonly List<OverlappingArea> OverlappingAreas = new List<OverlappingArea>();
        
        	#endregion
        
        	private void Start() {
        		factory.Bake(bakeSize.x, bakeSize.y, OverlappingAreas.ToArray());
        	}
        
        	private void Awake() {
        		bake1.onClick.AddListener(() => Bake(1));
        		bake5.onClick.AddListener(() => Bake(5));
        		bake10.onClick.AddListener(() => Bake(10));
        		bake20.onClick.AddListener(() => Bake(20));
        		bake50.onClick.AddListener(() => Bake(50));
        		bake100.onClick.AddListener(() => Bake(100));
        	}
        
        	private void Bake(int times) {
        		var s = new Stopwatch();
        		s.Start();
        		for (int i = 0; i < times; i++) {
        			factory.Bake(bakeSize.x, bakeSize.y, OverlappingAreas.ToArray());
        		}
        		s.Stop();
        		Debug.Log("Median Time: " + s.Elapsed.TotalMilliseconds / times + "ms");
        	}
        }
        

}