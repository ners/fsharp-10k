namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5433 = Foo of Foo5432 | Bar

[<RequireQualifiedAccess>]
module Foo5433 =
    let foo: Foo5433 = Foo5433.Foo Foo5432.foo
