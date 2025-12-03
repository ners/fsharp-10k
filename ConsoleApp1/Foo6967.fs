namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6967 = Foo of Foo6966 | Bar

[<RequireQualifiedAccess>]
module Foo6967 =
    let foo: Foo6967 = Foo6967.Foo Foo6966.foo
