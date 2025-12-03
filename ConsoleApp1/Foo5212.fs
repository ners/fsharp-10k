namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5212 = Foo of Foo5211 | Bar

[<RequireQualifiedAccess>]
module Foo5212 =
    let foo: Foo5212 = Foo5212.Foo Foo5211.foo
