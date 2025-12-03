namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo475 = Foo of Foo474 | Bar

[<RequireQualifiedAccess>]
module Foo475 =
    let foo: Foo475 = Foo475.Foo Foo474.foo
