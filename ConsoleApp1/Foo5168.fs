namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5168 = Foo of Foo5167 | Bar

[<RequireQualifiedAccess>]
module Foo5168 =
    let foo: Foo5168 = Foo5168.Foo Foo5167.foo
