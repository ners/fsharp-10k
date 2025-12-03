namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5177 = Foo of Foo5176 | Bar

[<RequireQualifiedAccess>]
module Foo5177 =
    let foo: Foo5177 = Foo5177.Foo Foo5176.foo
