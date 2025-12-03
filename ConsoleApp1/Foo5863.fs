namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5863 = Foo of Foo5862 | Bar

[<RequireQualifiedAccess>]
module Foo5863 =
    let foo: Foo5863 = Foo5863.Foo Foo5862.foo
