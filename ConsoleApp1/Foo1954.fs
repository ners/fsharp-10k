namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1954 = Foo of Foo1953 | Bar

[<RequireQualifiedAccess>]
module Foo1954 =
    let foo: Foo1954 = Foo1954.Foo Foo1953.foo
