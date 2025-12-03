namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5741 = Foo of Foo5740 | Bar

[<RequireQualifiedAccess>]
module Foo5741 =
    let foo: Foo5741 = Foo5741.Foo Foo5740.foo
