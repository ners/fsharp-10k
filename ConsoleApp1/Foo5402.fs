namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5402 = Foo of Foo5401 | Bar

[<RequireQualifiedAccess>]
module Foo5402 =
    let foo: Foo5402 = Foo5402.Foo Foo5401.foo
