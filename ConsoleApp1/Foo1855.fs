namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1855 = Foo of Foo1854 | Bar

[<RequireQualifiedAccess>]
module Foo1855 =
    let foo: Foo1855 = Foo1855.Foo Foo1854.foo
