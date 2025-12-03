namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1759 = Foo of Foo1758 | Bar

[<RequireQualifiedAccess>]
module Foo1759 =
    let foo: Foo1759 = Foo1759.Foo Foo1758.foo
