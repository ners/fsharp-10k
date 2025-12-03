namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo534 = Foo of Foo533 | Bar

[<RequireQualifiedAccess>]
module Foo534 =
    let foo: Foo534 = Foo534.Foo Foo533.foo
