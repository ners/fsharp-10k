namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3635 = Foo of Foo3634 | Bar

[<RequireQualifiedAccess>]
module Foo3635 =
    let foo: Foo3635 = Foo3635.Foo Foo3634.foo
