namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5310 = Foo of Foo5309 | Bar

[<RequireQualifiedAccess>]
module Foo5310 =
    let foo: Foo5310 = Foo5310.Foo Foo5309.foo
