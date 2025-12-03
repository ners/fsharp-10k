namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5018 = Foo of Foo5017 | Bar

[<RequireQualifiedAccess>]
module Foo5018 =
    let foo: Foo5018 = Foo5018.Foo Foo5017.foo
