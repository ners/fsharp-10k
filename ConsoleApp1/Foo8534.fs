namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8534 = Foo of Foo8533 | Bar

[<RequireQualifiedAccess>]
module Foo8534 =
    let foo: Foo8534 = Foo8534.Foo Foo8533.foo
