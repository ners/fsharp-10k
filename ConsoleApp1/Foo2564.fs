namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2564 = Foo of Foo2563 | Bar

[<RequireQualifiedAccess>]
module Foo2564 =
    let foo: Foo2564 = Foo2564.Foo Foo2563.foo
