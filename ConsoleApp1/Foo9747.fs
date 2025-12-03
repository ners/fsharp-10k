namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9747 = Foo of Foo9746 | Bar

[<RequireQualifiedAccess>]
module Foo9747 =
    let foo: Foo9747 = Foo9747.Foo Foo9746.foo
