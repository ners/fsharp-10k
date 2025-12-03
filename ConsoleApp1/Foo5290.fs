namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5290 = Foo of Foo5289 | Bar

[<RequireQualifiedAccess>]
module Foo5290 =
    let foo: Foo5290 = Foo5290.Foo Foo5289.foo
