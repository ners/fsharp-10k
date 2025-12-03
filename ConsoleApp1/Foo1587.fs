namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1587 = Foo of Foo1586 | Bar

[<RequireQualifiedAccess>]
module Foo1587 =
    let foo: Foo1587 = Foo1587.Foo Foo1586.foo
