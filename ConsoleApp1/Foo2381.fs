namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2381 = Foo of Foo2380 | Bar

[<RequireQualifiedAccess>]
module Foo2381 =
    let foo: Foo2381 = Foo2381.Foo Foo2380.foo
