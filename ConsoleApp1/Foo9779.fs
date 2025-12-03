namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9779 = Foo of Foo9778 | Bar

[<RequireQualifiedAccess>]
module Foo9779 =
    let foo: Foo9779 = Foo9779.Foo Foo9778.foo
