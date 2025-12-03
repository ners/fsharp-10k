namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9841 = Foo of Foo9840 | Bar

[<RequireQualifiedAccess>]
module Foo9841 =
    let foo: Foo9841 = Foo9841.Foo Foo9840.foo
