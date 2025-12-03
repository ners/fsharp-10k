namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6983 = Foo of Foo6982 | Bar

[<RequireQualifiedAccess>]
module Foo6983 =
    let foo: Foo6983 = Foo6983.Foo Foo6982.foo
