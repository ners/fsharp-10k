namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2552 = Foo of Foo2551 | Bar

[<RequireQualifiedAccess>]
module Foo2552 =
    let foo: Foo2552 = Foo2552.Foo Foo2551.foo
