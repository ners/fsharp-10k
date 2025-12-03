namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9433 = Foo of Foo9432 | Bar

[<RequireQualifiedAccess>]
module Foo9433 =
    let foo: Foo9433 = Foo9433.Foo Foo9432.foo
