namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5462 = Foo of Foo5461 | Bar

[<RequireQualifiedAccess>]
module Foo5462 =
    let foo: Foo5462 = Foo5462.Foo Foo5461.foo
