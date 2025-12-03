namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5076 = Foo of Foo5075 | Bar

[<RequireQualifiedAccess>]
module Foo5076 =
    let foo: Foo5076 = Foo5076.Foo Foo5075.foo
