namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5417 = Foo of Foo5416 | Bar

[<RequireQualifiedAccess>]
module Foo5417 =
    let foo: Foo5417 = Foo5417.Foo Foo5416.foo
