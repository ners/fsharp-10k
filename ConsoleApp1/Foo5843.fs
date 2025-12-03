namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5843 = Foo of Foo5842 | Bar

[<RequireQualifiedAccess>]
module Foo5843 =
    let foo: Foo5843 = Foo5843.Foo Foo5842.foo
