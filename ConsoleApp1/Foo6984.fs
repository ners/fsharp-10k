namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6984 = Foo of Foo6983 | Bar

[<RequireQualifiedAccess>]
module Foo6984 =
    let foo: Foo6984 = Foo6984.Foo Foo6983.foo
