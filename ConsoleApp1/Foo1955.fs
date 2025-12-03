namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1955 = Foo of Foo1954 | Bar

[<RequireQualifiedAccess>]
module Foo1955 =
    let foo: Foo1955 = Foo1955.Foo Foo1954.foo
