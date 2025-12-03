namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5574 = Foo of Foo5573 | Bar

[<RequireQualifiedAccess>]
module Foo5574 =
    let foo: Foo5574 = Foo5574.Foo Foo5573.foo
