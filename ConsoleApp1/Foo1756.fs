namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1756 = Foo of Foo1755 | Bar

[<RequireQualifiedAccess>]
module Foo1756 =
    let foo: Foo1756 = Foo1756.Foo Foo1755.foo
