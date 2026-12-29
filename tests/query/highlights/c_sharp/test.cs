using System;
// <- @keyword.import
//    ^^^^^^ @module
//          ^ @punctuation.delimiter
using System.Collections.Generic;
//    ^^^^^^ @module
//           ^^^^^^^^^^^ @module
//                       ^^^^^^^ @module
using static System.Math;
//           ^^^^^^ @module
//                  ^^^^ @type
using Builder = System.Text.StringBuilder;
//    ^^^^^^^ @type.definition
//              ^^^^^^ @module
//                     ^^^^ @module
//                          ^^^^^^^^^^^^^ @type

#region Shapes
//      ^^^^^^ @comment
#if DEBUG && (NET || !TRACE)
//  ^^^^^ @constant
//            ^^^ @constant
//                    ^^^^^ @constant
#endif
#endregion

namespace Test
// <- @keyword.type
//        ^^^^ @module
{
    public class Point : IShape
//  ^^^^^^ @keyword.modifier
//         ^^^^^ @keyword.type
//               ^^^^^ @type
//                     ^ @punctuation.delimiter
//                       ^^^^^^ @type
    {
        private const int Max = 10;
//      ^^^^^^^ @keyword.modifier
//              ^^^^^ @keyword.modifier
//                    ^^^ @type.builtin
//                        ^^^ @constant
//                              ^^ @number

        public string Name { get; set; }
//             ^^^^^^ @type.builtin
//                    ^^^^ @property
//                           ^^^ @keyword

        public async Task<int> Run(string arg, double x = 1.5)
//             ^^^^^ @keyword.coroutine
//                   ^^^^ @type
//                             ^^^ @function.method
//                                        ^^^ @variable.parameter
//                                                        ^^^ @number.float
        {
            if (arg == null || !this.Ready)
//          ^^ @keyword.conditional
//                  ^^ @operator
//                     ^^^^ @constant.builtin
//                              ^^^^ @variable.builtin
                throw new ArgumentException("bad\n");
//              ^^^^^ @keyword.exception
//                    ^^^ @keyword.operator
//                        ^^^^^^^^^^^^^^^^^ @type
//                                          ^^^^ @string
//                                              ^^ @string.escape
            foreach (var c in arg)
//          ^^^^^^^ @keyword.repeat
//                         ^^ @keyword.operator
                Console.WriteLine($"{c}", 'a', true);
//                      ^^^^^^^^^ @function.method.call
//                                        ^^^ @character
//                                             ^^^^ @boolean
            return await Next();
//          ^^^^^^ @keyword.return
//                 ^^^^^ @keyword.coroutine
//                       ^^^^ @function.method.call
        }

        System.Text.StringBuilder Describe(object shape)
//      ^^^^^^ @type
//             ^^^^ @type
//                  ^^^^^^^^^^^^^ @type
        {
            const string Unit = "cm";
//                       ^^^^ @constant
            var text = $"Size: {shape.Width:F2} {Unit}";
//                     ^^ @string
//                       ^^^^^^ @string
//                             ^ @punctuation.special
//                              ^^^^^ @variable
//                                    ^^^^^ @variable.member
//                                          ^^ @string
//                                               ^^^^ @variable
//                              ^^^^^ @!string
//                                    ^^^^^ @!string
//                                               ^^^^ @!string
            shape?.Draw();
//                 ^^^^ @function.method.call
            shape?.Convert<int>();
//                 ^^^^^^^ @function.method.call
            var parent = shape?.Parent;
//                              ^^^^^^ @variable.member
            if (shape is Point || shape is Circle { Radius: 1 })
//                       ^^^^^ @type
//                                         ^^^^^^ @type
                return default(Builder);
//                             ^^^^^^^ @type
            switch (shape)
            {
                case Color.Red:
//                         ^^^ @constant
                    goto case Color.Blue;
//                                  ^^^^ @constant
            }
        }
    }

    static class Extensions
    {
        extension(string text)
//      ^^^^^^^^^ @keyword.type
        {
            object Pairs() =>
                from a in text
                join b in text on a equals b into matches
//              ^^^^ @keyword
//                             ^^ @keyword
//                                  ^^^^^^ @keyword
//                                           ^^^^ @keyword
                select matches into found
//                             ^^^^ @keyword
                select found;
        }
    }

    enum Color { Red, Blue = 2 }
//       ^^^^^ @type
//               ^^^ @constant
//                    ^^^^ @constant

    namespace Inner.Parts
//            ^^^^^ @module
//                  ^^^^^ @module
    {
    }
}

namespace Company.Product.Tests
//        ^^^^^^^ @module
//                ^^^^^^^ @module
//                        ^^^^^ @module
{
}
