namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5421 = Foo of Foo5420 | Bar

[<RequireQualifiedAccess>]
module Foo5421 =
    let foo: Foo5421 = Foo5421.Foo Foo5420.foo
