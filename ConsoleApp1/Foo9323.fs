namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9323 = Foo of Foo9322 | Bar

[<RequireQualifiedAccess>]
module Foo9323 =
    let foo: Foo9323 = Foo9323.Foo Foo9322.foo
