namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3151 = Foo of Foo3150 | Bar

[<RequireQualifiedAccess>]
module Foo3151 =
    let foo: Foo3151 = Foo3151.Foo Foo3150.foo
