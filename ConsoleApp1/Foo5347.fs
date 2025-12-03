namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5347 = Foo of Foo5346 | Bar

[<RequireQualifiedAccess>]
module Foo5347 =
    let foo: Foo5347 = Foo5347.Foo Foo5346.foo
