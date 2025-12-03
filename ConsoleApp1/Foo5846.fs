namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5846 = Foo of Foo5845 | Bar

[<RequireQualifiedAccess>]
module Foo5846 =
    let foo: Foo5846 = Foo5846.Foo Foo5845.foo
