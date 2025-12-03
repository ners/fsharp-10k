namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9075 = Foo of Foo9074 | Bar

[<RequireQualifiedAccess>]
module Foo9075 =
    let foo: Foo9075 = Foo9075.Foo Foo9074.foo
