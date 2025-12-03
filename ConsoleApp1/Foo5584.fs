namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5584 = Foo of Foo5583 | Bar

[<RequireQualifiedAccess>]
module Foo5584 =
    let foo: Foo5584 = Foo5584.Foo Foo5583.foo
