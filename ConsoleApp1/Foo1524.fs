namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1524 = Foo of Foo1523 | Bar

[<RequireQualifiedAccess>]
module Foo1524 =
    let foo: Foo1524 = Foo1524.Foo Foo1523.foo
