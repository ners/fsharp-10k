namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5984 = Foo of Foo5983 | Bar

[<RequireQualifiedAccess>]
module Foo5984 =
    let foo: Foo5984 = Foo5984.Foo Foo5983.foo
