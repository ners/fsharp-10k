namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6955 = Foo of Foo6954 | Bar

[<RequireQualifiedAccess>]
module Foo6955 =
    let foo: Foo6955 = Foo6955.Foo Foo6954.foo
