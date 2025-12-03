namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1404 = Foo of Foo1403 | Bar

[<RequireQualifiedAccess>]
module Foo1404 =
    let foo: Foo1404 = Foo1404.Foo Foo1403.foo
