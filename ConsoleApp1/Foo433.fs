namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo433 = Foo of Foo432 | Bar

[<RequireQualifiedAccess>]
module Foo433 =
    let foo: Foo433 = Foo433.Foo Foo432.foo
