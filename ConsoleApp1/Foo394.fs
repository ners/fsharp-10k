namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo394 = Foo of Foo393 | Bar

[<RequireQualifiedAccess>]
module Foo394 =
    let foo: Foo394 = Foo394.Foo Foo393.foo
