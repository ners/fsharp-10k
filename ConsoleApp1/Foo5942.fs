namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5942 = Foo of Foo5941 | Bar

[<RequireQualifiedAccess>]
module Foo5942 =
    let foo: Foo5942 = Foo5942.Foo Foo5941.foo
