namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1636 = Foo of Foo1635 | Bar

[<RequireQualifiedAccess>]
module Foo1636 =
    let foo: Foo1636 = Foo1636.Foo Foo1635.foo
