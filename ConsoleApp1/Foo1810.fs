namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1810 = Foo of Foo1809 | Bar

[<RequireQualifiedAccess>]
module Foo1810 =
    let foo: Foo1810 = Foo1810.Foo Foo1809.foo
