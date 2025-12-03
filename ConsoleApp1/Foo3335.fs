namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3335 = Foo of Foo3334 | Bar

[<RequireQualifiedAccess>]
module Foo3335 =
    let foo: Foo3335 = Foo3335.Foo Foo3334.foo
