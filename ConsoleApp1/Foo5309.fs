namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5309 = Foo of Foo5308 | Bar

[<RequireQualifiedAccess>]
module Foo5309 =
    let foo: Foo5309 = Foo5309.Foo Foo5308.foo
