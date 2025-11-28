using System;
using System.Linq.Expressions;
using static System.Globalization.CultureInfo;

namespace ARIDotNetCoreAutomationFrameWork.Helpers
{
    public class JQueryHelper : OpenQA.Selenium.By
    {
        /// <summary>
        /// jQuery selector
        /// </summary>
        public static JQueryBy jQuery(string selector)
        {
            return new JQueryBy("(\"" + selector + "\")");
        }

        /// <summary>
        /// Specialized "By" class for jQuery selector
        /// </summary>
        public class JQueryBy
        {
            public string Selector
            {
                get;
                set;
            }

            /// <summary>
            /// Set Selector property
            /// </summary>
            /// <param name="selector">JQuery selector</param>
            public JQueryBy(string selector)
            {
                this.Selector = selector;
            }

            #region ----Tree Traversal----


            /// <summary>
            /// Adds elements to the set of matched elements.
            /// </summary>
            /// <param name="selector"></param>
            /// <returns></returns>
            public JQueryBy Add(string selector) => Function("add", Required(() => selector));
            /// <summary>
            /// Add the previous set of elements on the stack to the current set, optionally filtered by a selector.
            /// </summary>
            /// <param name="selector"></param>
            /// <returns></returns>
            public JQueryBy AddBack(string selector) => Function("addBack", NullOrNotEmpty(() => selector));
            /// <summary>
            /// Match children node
            /// </summary>
            /// <param name="selector">JQuery selector</param>
            /// <returns>JQueryBy object</returns>
            public JQueryBy Children(string selector = "")
            {
                return Function("children", selector);
            }

            /// <summary>
            /// Match closest node
            /// </summary>
            /// <param name="selector">JQuery selector</param>
            /// <returns>JQueryBy object</returns>
            public JQueryBy Closest(string selector = "")
            {
                return Function("closest", selector);
            }
            /// <summary>
            /// Get the children of each element in the set of matched elements, including text and comment nodes.
            /// </summary>
            /// <returns></returns>
            public JQueryBy Contents() => Function("contents");

            /// <summary>
            /// Reduce the set of matched elements to the even ones in the set, numbered from zero
            /// </summary>
            /// <returns></returns>
            public JQueryBy Even() => Function("even");

            /// <summary>
            /// Match descendant node
            /// </summary>
            /// <param name="selector">JQuery selector</param>
            /// <returns>JQueryBy object</returns>
            public JQueryBy Find(string selector = "")
            {
                return Function("find", selector);
            }

            /// <summary>
            /// Check the current matched set of elements against a selector, element, or jQuery object and return
            /// if at least one of these elements matches the given arguments.
            /// </summary>
            /// <param name="selector"></param>
            /// <returns></returns>
            public JQueryBy Is(string selector) => Function("is", Required(() => selector));

            /// <summary>
            /// Match immediately following sibling node
            /// </summary>
            /// <param name="selector">JQuery selector</param>
            /// <returns>JQueryBy object</returns>
            public JQueryBy Next(string selector = "")
            {
                return Function("next", selector);
            }

            /// <summary>
            /// Match all following sibling nodes
            /// </summary>
            /// <param name="selector">JQuery selector</param>
            /// <returns>JQueryBy object</returns>
            public JQueryBy NextAll(string selector = "")
            {
                return Function("nextAll", selector);
            }

            /// <summary>
            /// Match all following siblings up to but not including the element matched by the selector
            /// </summary>
            /// <param name="selector">JQuery selector to indicate where to stop matching following siblings node</param>
            /// <param name="filter">JQuery selector to match node</param>
            /// <returns>JQueryBy object</returns>
            public JQueryBy NextUntil(string selector = "", string filter = "")
            {
                return Function("nextUntil", selector, filter);
            }

            /// <summary>
            /// Reduce the set of matched elements to the odd ones in the set, numbered from zero.
            /// </summary>
            /// <returns></returns>
            public JQueryBy Odd() => Function("odd");

            /// <summary>
            /// Match the closest ancestor node
            /// </summary>
            /// <returns>JQueryBy object</returns>
            public JQueryBy OffsetParent()
            {
                return Function("offsetParent");
            }

            /// <summary>
            /// Match the parent node
            /// </summary>
            /// <param name="selector">JQuery selector</param>
            /// <returns>JQueryBy object</returns>
            public JQueryBy Parent(string selector = "")
            {
                return Function("parent", selector);
            }

            /// <summary>
            /// Match ancestor nodes
            /// </summary>
            /// <param name="selector">JQuery selector</param>
            /// <returns>JQueryBy object</returns>
            public JQueryBy Parents(string selector = "")
            {
                return Function("parents", selector);
            }

            /// <summary>
            /// Match ancestor nodes up to but not including the element matched by the selector
            /// </summary>
            /// <param name="selector">JQuery selector to indicate where to stop matching ancestor node</param>
            /// <param name="filter">JQuery selector to match node</param>
            /// <returns>JQueryBy object</returns>
            public JQueryBy ParentsUntil(string selector = "", string filter = "")
            {
                return Function("parentsUntil", selector, filter);
            }

            /// <summary>
            /// Match immediately preceding sibling node
            /// </summary>
            /// <param name="selector">JQuery selector</param>
            /// <returns>JQueryBy object</returns>
            public JQueryBy Prev(string selector = "")
            {
                return Function("prev", selector);
            }

            /// <summary>
            /// Match all preceding sibling nodes
            /// </summary>
            /// <param name="selector">JQuery selector</param>
            /// <returns>JQueryBy object</returns>
            public JQueryBy PrevAll(string selector = "")
            {
                return Function("prevAll", selector);
            }

            /// <summary>
            /// Match all preceding siblings up to but not including the element matched by the selector
            /// </summary>
            /// <param name="selector">JQuery selector to indicate where to stop matching preceding siblings node</param>
            /// <param name="filter">JQuery selector to match node</param>
            /// <returns>JQueryBy object</returns>
            public JQueryBy PrevUntil(string selector = "", string filter = "")
            {
                return Function("prevUntil", selector, filter);
            }

            /// <summary>
            /// Match all siblings
            /// </summary>
            /// <param name="selector">JQuery selector</param>
            /// <returns>JQueryBy object</returns>
            public JQueryBy Siblings(string selector = "")
            {
                return Function("siblings", selector);
            }

            /// <summary>
            /// End the most recent filtering operation in the current chain and return the set of matched elements to its previous state.
            /// </summary>
            /// <returns>JQueryBy object</returns>
            public JQueryBy End()
            {
                return Function("end");
            }

            /// <summary>Reduce the set of matched elements to a subset specified by a range of indexes.</summary>
            /// <param name="start">
            /// An integer indicating the 0-based position at which the elements begin to be selected. If negative, it
            /// indicates an offset from the end of the set.
            /// </param>
            /// <returns>The Selenium jQuery selector.</returns>
            public JQueryBy Slice(int start) => Slice(start, null);

            /// <summary>Reduce the set of matched elements to a subset specified by a range of indexes.</summary>
            /// <param name="start">
            /// An integer indicating the 0-based position at which the elements begin to be selected. If negative, it
            /// indicates an offset from the end of the set.
            /// </param>
            /// <param name="end">
            /// An integer indicating the 0-based position at which the elements stop being selected. If negative, it
            /// indicates an offset from the end of the set. If omitted, the range continues until the end of the set.
            /// </param>
            /// <returns>The Selenium jQuery selector.</returns>
            public JQueryBy Slice(int start, int? end) =>
                Function("slice", end.HasValue ? $"{start}, {end}" : start.ToString(InvariantCulture), "");

            #endregion

            #region -----Filtering----
            /// <summary>
            /// Match node with index
            /// </summary>
            /// <param name="index">0 based index</param>
            /// <returns>JQueryBy object</returns>
            public JQueryBy Eq(int index)
            {
                return Function("eq", index.ToString());
            }

            /// <summary>
            /// Match first node from a set
            /// </summary>
            /// <returns>JQueryBy object</returns>
            public JQueryBy First()
            {
                return Function("first");
            }

            /// <summary>
            /// Match set of nodes that have a descendant that matches the selector
            /// </summary>
            /// <param name="selector">JQuery selector</param>
            /// <returns>JQueryBy object</returns>
            public JQueryBy Has(string selector)
            {
                return Function("has", selector);
            }

            /// <summary>
            /// Match last node from a set
            /// </summary>
            /// <returns>JQueryBy object</returns>
            public JQueryBy Last()
            {
                return Function("last");
            }

            /// <summary>
            /// Do not match the selector node
            /// </summary>
            /// <param name="selector">JQuery selector</param>
            /// <returns>JQueryBy object</returns>
            public JQueryBy Not(string selector)
            {
                return Function("not", selector);
            }

            /// <summary>
            /// Remove the set of matched nodes
            /// </summary>
            /// <param name="selector">JQuery selector</param>
            /// <returns>JQueryBy object</returns>
            public JQueryBy Remove(string selector = "")
            {
                return Function("remove", selector);
            }

            /// <summary>
            /// Create copy of matched nodes
            /// </summary>
            /// <param name="selector"></param>
            /// <returns>JQueryBy object</returns>
            public JQueryBy Clone(string selector = "")
            {
                return Function("clone", selector);
            }
            #endregion

            /// <summary>
            /// Create JQueryBy object with JQuery selector
            /// </summary>
            /// <param name="func">JQuery function</param>
            /// <param name="selector">JQuery selector</param>
            /// <param name="additionalArg">JQuery selector to specify filter</param>
            /// <returns>JQueryBy object</returns>
            private JQueryBy Function(string func, string selector = "", string additionalArg = "")
            {
                //Add quotes to selector
                if (selector != "")
                    selector = "\"" + selector + "\"";

                //Add additional paramater
                if (additionalArg != "")
                    selector += ",\"" + additionalArg + "\"";

                //Add either: .func() or .func("selector") to original selector
                return new JQueryBy(this.Selector + "." + func + "(" + selector + ")");
            }

            /// <summary>
            /// Match exact text of element
            /// </summary>
            /// <param name="selector">Text value to match</param>
            /// <returns>JQueryBy object</returns>
            public JQueryBy Filter(string selector = "")
            {
                return new JQueryBy(String.Format("{0}.{1}({2})", this.Selector, "filter", "function() { return $(this).text().trim() === '" + selector + "'; }".Replace("\"", "")));
            }

            #region validate selectors
            internal static TType NotNull<TType>(Expression<Func<TType>> memberExpression)
            where TType : class
            {
                var paramName = ((MemberExpression)memberExpression.Body).Member.Name;
                return memberExpression.Compile().Invoke() ?? throw new ArgumentNullException(paramName);
            }

            internal static string NullOrNotEmpty(Expression<Func<string>> memberExpression)
            {
                var paramName = ((MemberExpression)memberExpression.Body).Member.Name;
                var value = memberExpression.Compile().Invoke();
                return value == null || !string.IsNullOrEmpty(value.Trim())
                    ? value
                    : throw new ArgumentException("Argument must be null or not-empty", paramName);
            }

            internal static string Required(Expression<Func<string>> memberExpression)
            {
                var paramName = ((MemberExpression)memberExpression.Body).Member.Name;
                var value = memberExpression.Compile().Invoke();
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentNullException(paramName);
                }

                return value;
            }
            #endregion

        }
    }
}
