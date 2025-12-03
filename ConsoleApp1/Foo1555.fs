namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1555 = Foo of Foo1554 | Bar

[<RequireQualifiedAccess>]
module Foo1555 =
    let foo: Foo1555 = Foo1555.Foo Foo1554.foo
