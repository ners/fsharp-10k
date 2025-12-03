namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6601 = Foo of Foo6600 | Bar

[<RequireQualifiedAccess>]
module Foo6601 =
    let foo: Foo6601 = Foo6601.Foo Foo6600.foo
