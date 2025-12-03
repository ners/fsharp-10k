namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3303 = Foo of Foo3302 | Bar

[<RequireQualifiedAccess>]
module Foo3303 =
    let foo: Foo3303 = Foo3303.Foo Foo3302.foo
