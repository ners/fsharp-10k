namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2563 = Foo of Foo2562 | Bar

[<RequireQualifiedAccess>]
module Foo2563 =
    let foo: Foo2563 = Foo2563.Foo Foo2562.foo
