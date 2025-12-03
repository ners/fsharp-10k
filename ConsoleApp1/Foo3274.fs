namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3274 = Foo of Foo3273 | Bar

[<RequireQualifiedAccess>]
module Foo3274 =
    let foo: Foo3274 = Foo3274.Foo Foo3273.foo
