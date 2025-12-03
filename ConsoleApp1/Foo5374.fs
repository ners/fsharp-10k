namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5374 = Foo of Foo5373 | Bar

[<RequireQualifiedAccess>]
module Foo5374 =
    let foo: Foo5374 = Foo5374.Foo Foo5373.foo
