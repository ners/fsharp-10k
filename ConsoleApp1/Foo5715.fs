namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5715 = Foo of Foo5714 | Bar

[<RequireQualifiedAccess>]
module Foo5715 =
    let foo: Foo5715 = Foo5715.Foo Foo5714.foo
