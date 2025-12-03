namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6318 = Foo of Foo6317 | Bar

[<RequireQualifiedAccess>]
module Foo6318 =
    let foo: Foo6318 = Foo6318.Foo Foo6317.foo
