namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6433 = Foo of Foo6432 | Bar

[<RequireQualifiedAccess>]
module Foo6433 =
    let foo: Foo6433 = Foo6433.Foo Foo6432.foo
