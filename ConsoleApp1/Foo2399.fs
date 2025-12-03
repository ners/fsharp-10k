namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2399 = Foo of Foo2398 | Bar

[<RequireQualifiedAccess>]
module Foo2399 =
    let foo: Foo2399 = Foo2399.Foo Foo2398.foo
