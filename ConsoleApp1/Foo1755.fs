namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1755 = Foo of Foo1754 | Bar

[<RequireQualifiedAccess>]
module Foo1755 =
    let foo: Foo1755 = Foo1755.Foo Foo1754.foo
