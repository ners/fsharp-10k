namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5169 = Foo of Foo5168 | Bar

[<RequireQualifiedAccess>]
module Foo5169 =
    let foo: Foo5169 = Foo5169.Foo Foo5168.foo
