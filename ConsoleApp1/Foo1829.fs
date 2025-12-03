namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1829 = Foo of Foo1828 | Bar

[<RequireQualifiedAccess>]
module Foo1829 =
    let foo: Foo1829 = Foo1829.Foo Foo1828.foo
