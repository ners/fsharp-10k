namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3328 = Foo of Foo3327 | Bar

[<RequireQualifiedAccess>]
module Foo3328 =
    let foo: Foo3328 = Foo3328.Foo Foo3327.foo
