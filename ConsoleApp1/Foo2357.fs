namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2357 = Foo of Foo2356 | Bar

[<RequireQualifiedAccess>]
module Foo2357 =
    let foo: Foo2357 = Foo2357.Foo Foo2356.foo
