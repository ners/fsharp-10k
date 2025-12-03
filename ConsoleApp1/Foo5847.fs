namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5847 = Foo of Foo5846 | Bar

[<RequireQualifiedAccess>]
module Foo5847 =
    let foo: Foo5847 = Foo5847.Foo Foo5846.foo
