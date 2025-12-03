namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2700 = Foo of Foo2699 | Bar

[<RequireQualifiedAccess>]
module Foo2700 =
    let foo: Foo2700 = Foo2700.Foo Foo2699.foo
