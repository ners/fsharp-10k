namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5448 = Foo of Foo5447 | Bar

[<RequireQualifiedAccess>]
module Foo5448 =
    let foo: Foo5448 = Foo5448.Foo Foo5447.foo
