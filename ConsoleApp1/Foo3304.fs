namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3304 = Foo of Foo3303 | Bar

[<RequireQualifiedAccess>]
module Foo3304 =
    let foo: Foo3304 = Foo3304.Foo Foo3303.foo
