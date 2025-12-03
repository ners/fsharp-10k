namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6538 = Foo of Foo6537 | Bar

[<RequireQualifiedAccess>]
module Foo6538 =
    let foo: Foo6538 = Foo6538.Foo Foo6537.foo
