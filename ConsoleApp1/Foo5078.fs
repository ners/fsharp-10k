namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5078 = Foo of Foo5077 | Bar

[<RequireQualifiedAccess>]
module Foo5078 =
    let foo: Foo5078 = Foo5078.Foo Foo5077.foo
