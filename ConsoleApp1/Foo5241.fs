namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5241 = Foo of Foo5240 | Bar

[<RequireQualifiedAccess>]
module Foo5241 =
    let foo: Foo5241 = Foo5241.Foo Foo5240.foo
