namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9800 = Foo of Foo9799 | Bar

[<RequireQualifiedAccess>]
module Foo9800 =
    let foo: Foo9800 = Foo9800.Foo Foo9799.foo
