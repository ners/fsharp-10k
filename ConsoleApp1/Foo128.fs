namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo128 = Foo of Foo127 | Bar

[<RequireQualifiedAccess>]
module Foo128 =
    let foo: Foo128 = Foo128.Foo Foo127.foo
