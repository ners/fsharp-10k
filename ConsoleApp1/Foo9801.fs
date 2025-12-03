namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9801 = Foo of Foo9800 | Bar

[<RequireQualifiedAccess>]
module Foo9801 =
    let foo: Foo9801 = Foo9801.Foo Foo9800.foo
