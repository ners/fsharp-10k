namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1748 = Foo of Foo1747 | Bar

[<RequireQualifiedAccess>]
module Foo1748 =
    let foo: Foo1748 = Foo1748.Foo Foo1747.foo
