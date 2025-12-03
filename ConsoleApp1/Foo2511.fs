namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2511 = Foo of Foo2510 | Bar

[<RequireQualifiedAccess>]
module Foo2511 =
    let foo: Foo2511 = Foo2511.Foo Foo2510.foo
