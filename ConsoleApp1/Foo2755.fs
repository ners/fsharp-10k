namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2755 = Foo of Foo2754 | Bar

[<RequireQualifiedAccess>]
module Foo2755 =
    let foo: Foo2755 = Foo2755.Foo Foo2754.foo
