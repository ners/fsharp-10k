namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9406 = Foo of Foo9405 | Bar

[<RequireQualifiedAccess>]
module Foo9406 =
    let foo: Foo9406 = Foo9406.Foo Foo9405.foo
