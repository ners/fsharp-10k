namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2 = Foo of Foo1 | Bar

[<RequireQualifiedAccess>]
module Foo2 =
    let foo: Foo2 = Foo2.Foo Foo1.foo
