namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5909 = Foo of Foo5908 | Bar

[<RequireQualifiedAccess>]
module Foo5909 =
    let foo: Foo5909 = Foo5909.Foo Foo5908.foo
