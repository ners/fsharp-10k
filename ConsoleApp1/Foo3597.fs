namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3597 = Foo of Foo3596 | Bar

[<RequireQualifiedAccess>]
module Foo3597 =
    let foo: Foo3597 = Foo3597.Foo Foo3596.foo
