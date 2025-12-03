namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1674 = Foo of Foo1673 | Bar

[<RequireQualifiedAccess>]
module Foo1674 =
    let foo: Foo1674 = Foo1674.Foo Foo1673.foo
