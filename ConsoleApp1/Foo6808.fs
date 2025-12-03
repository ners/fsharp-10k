namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6808 = Foo of Foo6807 | Bar

[<RequireQualifiedAccess>]
module Foo6808 =
    let foo: Foo6808 = Foo6808.Foo Foo6807.foo
