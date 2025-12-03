namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5137 = Foo of Foo5136 | Bar

[<RequireQualifiedAccess>]
module Foo5137 =
    let foo: Foo5137 = Foo5137.Foo Foo5136.foo
