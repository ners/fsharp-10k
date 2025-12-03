namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo135 = Foo of Foo134 | Bar

[<RequireQualifiedAccess>]
module Foo135 =
    let foo: Foo135 = Foo135.Foo Foo134.foo
