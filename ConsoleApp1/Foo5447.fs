namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5447 = Foo of Foo5446 | Bar

[<RequireQualifiedAccess>]
module Foo5447 =
    let foo: Foo5447 = Foo5447.Foo Foo5446.foo
