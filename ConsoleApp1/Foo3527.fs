namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3527 = Foo of Foo3526 | Bar

[<RequireQualifiedAccess>]
module Foo3527 =
    let foo: Foo3527 = Foo3527.Foo Foo3526.foo
