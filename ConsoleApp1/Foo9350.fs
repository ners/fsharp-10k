namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9350 = Foo of Foo9349 | Bar

[<RequireQualifiedAccess>]
module Foo9350 =
    let foo: Foo9350 = Foo9350.Foo Foo9349.foo
