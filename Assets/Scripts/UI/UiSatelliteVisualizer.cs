using System.Collections.Generic;
using System.Data;
using System.Linq;
using Assets.Scripts.Satellite.Config;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Scripts.UI
{
    public partial class UiManager : MonoBehaviour
    {

        private interface ICategoryOrConstellation
        {
            public string Name { get; }
            public bool Enabled { get; }
        }
        private class Category : ICategoryOrConstellation
        {
            public string Name { get; }
            public bool Enabled
            {
                get => constellations.Any(x => x.Enabled);
            }

            public readonly IReadOnlyCollection<Constellation> constellations;
            public Category(string name, IReadOnlyCollection<Constellation> constellations)
            {
                Name = name;
                this.constellations = constellations;
            }
        }
        private class Constellation : ICategoryOrConstellation
        {
            public string Name { get; }
            public bool Enabled { get; }

            public Constellation(string name, bool enabled)
            {
                Name = name;
                Enabled = enabled;
            }
        }


        private void SetupSatelliteVisualControls(MultiColumnTreeView tree)
        {
            tree.SetRootItems(GetSatelliteVisualRoots());
            tree.columns["name"].makeCell = () => new Label();
            tree.columns["enabled"].makeCell = () => new Toggle();
            tree.columns["name"].bindCell = (element, index) => (element as Label).text = tree.GetItemDataForId<ICategoryOrConstellation>(index).Name;
            tree.columns["enabled"].bindCell = (element, index) => (element as Toggle).value = tree.GetItemDataForId<ICategoryOrConstellation>(index).Enabled;
        }
        private List<TreeViewItemData<ICategoryOrConstellation>> GetSatelliteVisualRoots()
        {
            int id = 0;
            List<TreeViewItemData<ICategoryOrConstellation>> roots = new(SatelliteCategoryConfig.ALL_CATEGORIES.Count);
            foreach (var category in SatelliteCategoryConfig.ALL_CATEGORIES)
            {
                List<TreeViewItemData<ICategoryOrConstellation>> constellations = new(category.Members.Count);
                List<Constellation> constellationList = new List<Constellation>(category.Members.Count);
                foreach (var constellation in category.Members)
                {
                    Constellation constellationItemData = new(constellation.Name, true);//all start enabled by default
                    constellationList.Add(constellationItemData);
                    constellations.Add(new TreeViewItemData<ICategoryOrConstellation>(id++, constellationItemData));
                }

                Category categoryItemData = new(category.Name, constellationList);
                roots.Add(new TreeViewItemData<ICategoryOrConstellation>(id++, categoryItemData, constellations));
            }
            return roots;
        }
    }
}