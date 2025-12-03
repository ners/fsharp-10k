namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1433 = Foo of Foo1432 | Bar

[<RequireQualifiedAccess>]
module Foo1433 =
    let foo: Foo1433 = Foo1433.Foo Foo1432.foo
