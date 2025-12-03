namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1512 = Foo of Foo1511 | Bar

[<RequireQualifiedAccess>]
module Foo1512 =
    let foo: Foo1512 = Foo1512.Foo Foo1511.foo
