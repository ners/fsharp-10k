namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5011 = Foo of Foo5010 | Bar

[<RequireQualifiedAccess>]
module Foo5011 =
    let foo: Foo5011 = Foo5011.Foo Foo5010.foo
