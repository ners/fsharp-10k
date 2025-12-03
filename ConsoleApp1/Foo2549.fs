namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2549 = Foo of Foo2548 | Bar

[<RequireQualifiedAccess>]
module Foo2549 =
    let foo: Foo2549 = Foo2549.Foo Foo2548.foo
