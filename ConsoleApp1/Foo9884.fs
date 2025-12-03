namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9884 = Foo of Foo9883 | Bar

[<RequireQualifiedAccess>]
module Foo9884 =
    let foo: Foo9884 = Foo9884.Foo Foo9883.foo
