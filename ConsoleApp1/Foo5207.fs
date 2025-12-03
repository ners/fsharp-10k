namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5207 = Foo of Foo5206 | Bar

[<RequireQualifiedAccess>]
module Foo5207 =
    let foo: Foo5207 = Foo5207.Foo Foo5206.foo
