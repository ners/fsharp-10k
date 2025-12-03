namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1311 = Foo of Foo1310 | Bar

[<RequireQualifiedAccess>]
module Foo1311 =
    let foo: Foo1311 = Foo1311.Foo Foo1310.foo
