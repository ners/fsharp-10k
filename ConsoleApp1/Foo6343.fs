namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6343 = Foo of Foo6342 | Bar

[<RequireQualifiedAccess>]
module Foo6343 =
    let foo: Foo6343 = Foo6343.Foo Foo6342.foo
