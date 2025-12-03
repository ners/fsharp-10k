namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9699 = Foo of Foo9698 | Bar

[<RequireQualifiedAccess>]
module Foo9699 =
    let foo: Foo9699 = Foo9699.Foo Foo9698.foo
