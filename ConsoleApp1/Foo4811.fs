namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4811 = Foo of Foo4810 | Bar

[<RequireQualifiedAccess>]
module Foo4811 =
    let foo: Foo4811 = Foo4811.Foo Foo4810.foo
