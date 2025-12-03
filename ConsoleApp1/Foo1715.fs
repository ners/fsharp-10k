namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1715 = Foo of Foo1714 | Bar

[<RequireQualifiedAccess>]
module Foo1715 =
    let foo: Foo1715 = Foo1715.Foo Foo1714.foo
