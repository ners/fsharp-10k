namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1964 = Foo of Foo1963 | Bar

[<RequireQualifiedAccess>]
module Foo1964 =
    let foo: Foo1964 = Foo1964.Foo Foo1963.foo
