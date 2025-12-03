namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1767 = Foo of Foo1766 | Bar

[<RequireQualifiedAccess>]
module Foo1767 =
    let foo: Foo1767 = Foo1767.Foo Foo1766.foo
