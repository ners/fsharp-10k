namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5106 = Foo of Foo5105 | Bar

[<RequireQualifiedAccess>]
module Foo5106 =
    let foo: Foo5106 = Foo5106.Foo Foo5105.foo
