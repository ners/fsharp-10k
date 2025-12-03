namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo395 = Foo of Foo394 | Bar

[<RequireQualifiedAccess>]
module Foo395 =
    let foo: Foo395 = Foo395.Foo Foo394.foo
