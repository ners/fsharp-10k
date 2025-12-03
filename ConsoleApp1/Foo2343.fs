namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2343 = Foo of Foo2342 | Bar

[<RequireQualifiedAccess>]
module Foo2343 =
    let foo: Foo2343 = Foo2343.Foo Foo2342.foo
