namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1468 = Foo of Foo1467 | Bar

[<RequireQualifiedAccess>]
module Foo1468 =
    let foo: Foo1468 = Foo1468.Foo Foo1467.foo
