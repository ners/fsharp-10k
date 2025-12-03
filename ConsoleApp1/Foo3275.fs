namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3275 = Foo of Foo3274 | Bar

[<RequireQualifiedAccess>]
module Foo3275 =
    let foo: Foo3275 = Foo3275.Foo Foo3274.foo
