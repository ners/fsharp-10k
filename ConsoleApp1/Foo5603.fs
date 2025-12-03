namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5603 = Foo of Foo5602 | Bar

[<RequireQualifiedAccess>]
module Foo5603 =
    let foo: Foo5603 = Foo5603.Foo Foo5602.foo
