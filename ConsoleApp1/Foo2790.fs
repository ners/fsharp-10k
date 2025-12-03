namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2790 = Foo of Foo2789 | Bar

[<RequireQualifiedAccess>]
module Foo2790 =
    let foo: Foo2790 = Foo2790.Foo Foo2789.foo
