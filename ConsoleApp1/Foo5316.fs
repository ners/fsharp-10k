namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5316 = Foo of Foo5315 | Bar

[<RequireQualifiedAccess>]
module Foo5316 =
    let foo: Foo5316 = Foo5316.Foo Foo5315.foo
