namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6528 = Foo of Foo6527 | Bar

[<RequireQualifiedAccess>]
module Foo6528 =
    let foo: Foo6528 = Foo6528.Foo Foo6527.foo
