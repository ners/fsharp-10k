namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1967 = Foo of Foo1966 | Bar

[<RequireQualifiedAccess>]
module Foo1967 =
    let foo: Foo1967 = Foo1967.Foo Foo1966.foo
