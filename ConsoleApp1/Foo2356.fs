namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2356 = Foo of Foo2355 | Bar

[<RequireQualifiedAccess>]
module Foo2356 =
    let foo: Foo2356 = Foo2356.Foo Foo2355.foo
