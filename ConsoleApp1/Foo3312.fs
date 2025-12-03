namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3312 = Foo of Foo3311 | Bar

[<RequireQualifiedAccess>]
module Foo3312 =
    let foo: Foo3312 = Foo3312.Foo Foo3311.foo
