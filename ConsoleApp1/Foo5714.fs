namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5714 = Foo of Foo5713 | Bar

[<RequireQualifiedAccess>]
module Foo5714 =
    let foo: Foo5714 = Foo5714.Foo Foo5713.foo
