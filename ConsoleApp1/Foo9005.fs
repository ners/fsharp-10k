namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9005 = Foo of Foo9004 | Bar

[<RequireQualifiedAccess>]
module Foo9005 =
    let foo: Foo9005 = Foo9005.Foo Foo9004.foo
