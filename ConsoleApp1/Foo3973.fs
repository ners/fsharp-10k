namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3973 = Foo of Foo3972 | Bar

[<RequireQualifiedAccess>]
module Foo3973 =
    let foo: Foo3973 = Foo3973.Foo Foo3972.foo
