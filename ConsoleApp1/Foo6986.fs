namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6986 = Foo of Foo6985 | Bar

[<RequireQualifiedAccess>]
module Foo6986 =
    let foo: Foo6986 = Foo6986.Foo Foo6985.foo
