namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3700 = Foo of Foo3699 | Bar

[<RequireQualifiedAccess>]
module Foo3700 =
    let foo: Foo3700 = Foo3700.Foo Foo3699.foo
