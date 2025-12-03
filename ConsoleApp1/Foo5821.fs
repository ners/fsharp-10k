namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5821 = Foo of Foo5820 | Bar

[<RequireQualifiedAccess>]
module Foo5821 =
    let foo: Foo5821 = Foo5821.Foo Foo5820.foo
