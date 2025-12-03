namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo224 = Foo of Foo223 | Bar

[<RequireQualifiedAccess>]
module Foo224 =
    let foo: Foo224 = Foo224.Foo Foo223.foo
