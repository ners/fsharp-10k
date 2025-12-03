namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9988 = Foo of Foo9987 | Bar

[<RequireQualifiedAccess>]
module Foo9988 =
    let foo: Foo9988 = Foo9988.Foo Foo9987.foo
