namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5015 = Foo of Foo5014 | Bar

[<RequireQualifiedAccess>]
module Foo5015 =
    let foo: Foo5015 = Foo5015.Foo Foo5014.foo
