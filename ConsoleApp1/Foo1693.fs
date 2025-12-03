namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1693 = Foo of Foo1692 | Bar

[<RequireQualifiedAccess>]
module Foo1693 =
    let foo: Foo1693 = Foo1693.Foo Foo1692.foo
