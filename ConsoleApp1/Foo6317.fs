namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6317 = Foo of Foo6316 | Bar

[<RequireQualifiedAccess>]
module Foo6317 =
    let foo: Foo6317 = Foo6317.Foo Foo6316.foo
