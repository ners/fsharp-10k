namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5864 = Foo of Foo5863 | Bar

[<RequireQualifiedAccess>]
module Foo5864 =
    let foo: Foo5864 = Foo5864.Foo Foo5863.foo
