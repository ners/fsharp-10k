namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9324 = Foo of Foo9323 | Bar

[<RequireQualifiedAccess>]
module Foo9324 =
    let foo: Foo9324 = Foo9324.Foo Foo9323.foo
