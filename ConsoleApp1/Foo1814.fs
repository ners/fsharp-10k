namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1814 = Foo of Foo1813 | Bar

[<RequireQualifiedAccess>]
module Foo1814 =
    let foo: Foo1814 = Foo1814.Foo Foo1813.foo
