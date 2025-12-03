namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9421 = Foo of Foo9420 | Bar

[<RequireQualifiedAccess>]
module Foo9421 =
    let foo: Foo9421 = Foo9421.Foo Foo9420.foo
