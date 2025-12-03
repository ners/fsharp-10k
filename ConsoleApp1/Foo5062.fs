namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5062 = Foo of Foo5061 | Bar

[<RequireQualifiedAccess>]
module Foo5062 =
    let foo: Foo5062 = Foo5062.Foo Foo5061.foo
