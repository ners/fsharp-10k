namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5089 = Foo of Foo5088 | Bar

[<RequireQualifiedAccess>]
module Foo5089 =
    let foo: Foo5089 = Foo5089.Foo Foo5088.foo
