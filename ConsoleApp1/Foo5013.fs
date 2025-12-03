namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5013 = Foo of Foo5012 | Bar

[<RequireQualifiedAccess>]
module Foo5013 =
    let foo: Foo5013 = Foo5013.Foo Foo5012.foo
