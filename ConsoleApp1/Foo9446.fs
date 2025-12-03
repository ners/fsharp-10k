namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9446 = Foo of Foo9445 | Bar

[<RequireQualifiedAccess>]
module Foo9446 =
    let foo: Foo9446 = Foo9446.Foo Foo9445.foo
