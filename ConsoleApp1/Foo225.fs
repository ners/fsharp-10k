namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo225 = Foo of Foo224 | Bar

[<RequireQualifiedAccess>]
module Foo225 =
    let foo: Foo225 = Foo225.Foo Foo224.foo
