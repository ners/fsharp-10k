namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6380 = Foo of Foo6379 | Bar

[<RequireQualifiedAccess>]
module Foo6380 =
    let foo: Foo6380 = Foo6380.Foo Foo6379.foo
