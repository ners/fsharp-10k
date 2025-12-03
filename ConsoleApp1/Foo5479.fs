namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5479 = Foo of Foo5478 | Bar

[<RequireQualifiedAccess>]
module Foo5479 =
    let foo: Foo5479 = Foo5479.Foo Foo5478.foo
