namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1614 = Foo of Foo1613 | Bar

[<RequireQualifiedAccess>]
module Foo1614 =
    let foo: Foo1614 = Foo1614.Foo Foo1613.foo
