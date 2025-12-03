namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1760 = Foo of Foo1759 | Bar

[<RequireQualifiedAccess>]
module Foo1760 =
    let foo: Foo1760 = Foo1760.Foo Foo1759.foo
