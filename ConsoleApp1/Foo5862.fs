namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5862 = Foo of Foo5861 | Bar

[<RequireQualifiedAccess>]
module Foo5862 =
    let foo: Foo5862 = Foo5862.Foo Foo5861.foo
