namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5012 = Foo of Foo5011 | Bar

[<RequireQualifiedAccess>]
module Foo5012 =
    let foo: Foo5012 = Foo5012.Foo Foo5011.foo
