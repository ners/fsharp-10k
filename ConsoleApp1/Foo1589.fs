namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1589 = Foo of Foo1588 | Bar

[<RequireQualifiedAccess>]
module Foo1589 =
    let foo: Foo1589 = Foo1589.Foo Foo1588.foo
