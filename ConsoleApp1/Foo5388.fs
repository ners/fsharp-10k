namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5388 = Foo of Foo5387 | Bar

[<RequireQualifiedAccess>]
module Foo5388 =
    let foo: Foo5388 = Foo5388.Foo Foo5387.foo
