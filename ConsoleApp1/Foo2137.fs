namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2137 = Foo of Foo2136 | Bar

[<RequireQualifiedAccess>]
module Foo2137 =
    let foo: Foo2137 = Foo2137.Foo Foo2136.foo
