namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1841 = Foo of Foo1840 | Bar

[<RequireQualifiedAccess>]
module Foo1841 =
    let foo: Foo1841 = Foo1841.Foo Foo1840.foo
