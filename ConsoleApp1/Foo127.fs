namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo127 = Foo of Foo126 | Bar

[<RequireQualifiedAccess>]
module Foo127 =
    let foo: Foo127 = Foo127.Foo Foo126.foo
