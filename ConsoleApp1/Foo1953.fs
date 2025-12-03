namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1953 = Foo of Foo1952 | Bar

[<RequireQualifiedAccess>]
module Foo1953 =
    let foo: Foo1953 = Foo1953.Foo Foo1952.foo
