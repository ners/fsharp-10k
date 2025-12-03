namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3411 = Foo of Foo3410 | Bar

[<RequireQualifiedAccess>]
module Foo3411 =
    let foo: Foo3411 = Foo3411.Foo Foo3410.foo
