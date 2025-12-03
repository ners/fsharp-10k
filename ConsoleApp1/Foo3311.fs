namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3311 = Foo of Foo3310 | Bar

[<RequireQualifiedAccess>]
module Foo3311 =
    let foo: Foo3311 = Foo3311.Foo Foo3310.foo
