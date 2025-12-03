namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5845 = Foo of Foo5844 | Bar

[<RequireQualifiedAccess>]
module Foo5845 =
    let foo: Foo5845 = Foo5845.Foo Foo5844.foo
