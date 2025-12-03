namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5061 = Foo of Foo5060 | Bar

[<RequireQualifiedAccess>]
module Foo5061 =
    let foo: Foo5061 = Foo5061.Foo Foo5060.foo
