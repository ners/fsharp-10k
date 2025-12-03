namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9780 = Foo of Foo9779 | Bar

[<RequireQualifiedAccess>]
module Foo9780 =
    let foo: Foo9780 = Foo9780.Foo Foo9779.foo
