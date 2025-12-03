namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5019 = Foo of Foo5018 | Bar

[<RequireQualifiedAccess>]
module Foo5019 =
    let foo: Foo5019 = Foo5019.Foo Foo5018.foo
