namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5194 = Foo of Foo5193 | Bar

[<RequireQualifiedAccess>]
module Foo5194 =
    let foo: Foo5194 = Foo5194.Foo Foo5193.foo
