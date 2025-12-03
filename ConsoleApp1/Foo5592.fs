namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5592 = Foo of Foo5591 | Bar

[<RequireQualifiedAccess>]
module Foo5592 =
    let foo: Foo5592 = Foo5592.Foo Foo5591.foo
