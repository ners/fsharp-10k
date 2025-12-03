namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1733 = Foo of Foo1732 | Bar

[<RequireQualifiedAccess>]
module Foo1733 =
    let foo: Foo1733 = Foo1733.Foo Foo1732.foo
