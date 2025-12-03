namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo481 = Foo of Foo480 | Bar

[<RequireQualifiedAccess>]
module Foo481 =
    let foo: Foo481 = Foo481.Foo Foo480.foo
