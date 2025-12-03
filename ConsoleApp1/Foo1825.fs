namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1825 = Foo of Foo1824 | Bar

[<RequireQualifiedAccess>]
module Foo1825 =
    let foo: Foo1825 = Foo1825.Foo Foo1824.foo
