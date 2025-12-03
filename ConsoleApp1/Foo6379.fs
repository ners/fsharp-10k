namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6379 = Foo of Foo6378 | Bar

[<RequireQualifiedAccess>]
module Foo6379 =
    let foo: Foo6379 = Foo6379.Foo Foo6378.foo
