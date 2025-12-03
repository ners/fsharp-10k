namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5034 = Foo of Foo5033 | Bar

[<RequireQualifiedAccess>]
module Foo5034 =
    let foo: Foo5034 = Foo5034.Foo Foo5033.foo
