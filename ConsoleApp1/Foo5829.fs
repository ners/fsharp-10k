namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5829 = Foo of Foo5828 | Bar

[<RequireQualifiedAccess>]
module Foo5829 =
    let foo: Foo5829 = Foo5829.Foo Foo5828.foo
