namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo476 = Foo of Foo475 | Bar

[<RequireQualifiedAccess>]
module Foo476 =
    let foo: Foo476 = Foo476.Foo Foo475.foo
