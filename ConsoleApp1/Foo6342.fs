namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6342 = Foo of Foo6341 | Bar

[<RequireQualifiedAccess>]
module Foo6342 =
    let foo: Foo6342 = Foo6342.Foo Foo6341.foo
