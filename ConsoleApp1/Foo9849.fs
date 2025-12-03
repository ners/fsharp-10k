namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9849 = Foo of Foo9848 | Bar

[<RequireQualifiedAccess>]
module Foo9849 =
    let foo: Foo9849 = Foo9849.Foo Foo9848.foo
