namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1652 = Foo of Foo1651 | Bar

[<RequireQualifiedAccess>]
module Foo1652 =
    let foo: Foo1652 = Foo1652.Foo Foo1651.foo
