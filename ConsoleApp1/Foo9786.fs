namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9786 = Foo of Foo9785 | Bar

[<RequireQualifiedAccess>]
module Foo9786 =
    let foo: Foo9786 = Foo9786.Foo Foo9785.foo
