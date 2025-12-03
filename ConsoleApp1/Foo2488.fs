namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2488 = Foo of Foo2487 | Bar

[<RequireQualifiedAccess>]
module Foo2488 =
    let foo: Foo2488 = Foo2488.Foo Foo2487.foo
