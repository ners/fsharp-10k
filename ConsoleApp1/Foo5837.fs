namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5837 = Foo of Foo5836 | Bar

[<RequireQualifiedAccess>]
module Foo5837 =
    let foo: Foo5837 = Foo5837.Foo Foo5836.foo
