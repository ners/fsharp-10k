namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1615 = Foo of Foo1614 | Bar

[<RequireQualifiedAccess>]
module Foo1615 =
    let foo: Foo1615 = Foo1615.Foo Foo1614.foo
