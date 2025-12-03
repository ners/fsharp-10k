namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1768 = Foo of Foo1767 | Bar

[<RequireQualifiedAccess>]
module Foo1768 =
    let foo: Foo1768 = Foo1768.Foo Foo1767.foo
