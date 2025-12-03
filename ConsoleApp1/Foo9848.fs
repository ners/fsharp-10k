namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9848 = Foo of Foo9847 | Bar

[<RequireQualifiedAccess>]
module Foo9848 =
    let foo: Foo9848 = Foo9848.Foo Foo9847.foo
