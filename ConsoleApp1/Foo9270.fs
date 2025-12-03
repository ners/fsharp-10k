namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9270 = Foo of Foo9269 | Bar

[<RequireQualifiedAccess>]
module Foo9270 =
    let foo: Foo9270 = Foo9270.Foo Foo9269.foo
