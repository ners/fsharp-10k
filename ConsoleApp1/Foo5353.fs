namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5353 = Foo of Foo5352 | Bar

[<RequireQualifiedAccess>]
module Foo5353 =
    let foo: Foo5353 = Foo5353.Foo Foo5352.foo
