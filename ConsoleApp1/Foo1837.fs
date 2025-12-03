namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1837 = Foo of Foo1836 | Bar

[<RequireQualifiedAccess>]
module Foo1837 =
    let foo: Foo1837 = Foo1837.Foo Foo1836.foo
