namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1774 = Foo of Foo1773 | Bar

[<RequireQualifiedAccess>]
module Foo1774 =
    let foo: Foo1774 = Foo1774.Foo Foo1773.foo
