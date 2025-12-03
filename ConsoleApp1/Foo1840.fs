namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1840 = Foo of Foo1839 | Bar

[<RequireQualifiedAccess>]
module Foo1840 =
    let foo: Foo1840 = Foo1840.Foo Foo1839.foo
