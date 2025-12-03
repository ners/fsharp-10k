namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5060 = Foo of Foo5059 | Bar

[<RequireQualifiedAccess>]
module Foo5060 =
    let foo: Foo5060 = Foo5060.Foo Foo5059.foo
