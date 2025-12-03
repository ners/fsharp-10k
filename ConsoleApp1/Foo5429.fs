namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5429 = Foo of Foo5428 | Bar

[<RequireQualifiedAccess>]
module Foo5429 =
    let foo: Foo5429 = Foo5429.Foo Foo5428.foo
