namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5544 = Foo of Foo5543 | Bar

[<RequireQualifiedAccess>]
module Foo5544 =
    let foo: Foo5544 = Foo5544.Foo Foo5543.foo
