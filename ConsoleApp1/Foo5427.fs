namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5427 = Foo of Foo5426 | Bar

[<RequireQualifiedAccess>]
module Foo5427 =
    let foo: Foo5427 = Foo5427.Foo Foo5426.foo
