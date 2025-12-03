namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5774 = Foo of Foo5773 | Bar

[<RequireQualifiedAccess>]
module Foo5774 =
    let foo: Foo5774 = Foo5774.Foo Foo5773.foo
