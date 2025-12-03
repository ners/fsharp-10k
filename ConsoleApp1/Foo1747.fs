namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1747 = Foo of Foo1746 | Bar

[<RequireQualifiedAccess>]
module Foo1747 =
    let foo: Foo1747 = Foo1747.Foo Foo1746.foo
