namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5844 = Foo of Foo5843 | Bar

[<RequireQualifiedAccess>]
module Foo5844 =
    let foo: Foo5844 = Foo5844.Foo Foo5843.foo
