namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9004 = Foo of Foo9003 | Bar

[<RequireQualifiedAccess>]
module Foo9004 =
    let foo: Foo9004 = Foo9004.Foo Foo9003.foo
