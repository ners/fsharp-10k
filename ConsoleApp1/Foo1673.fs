namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1673 = Foo of Foo1672 | Bar

[<RequireQualifiedAccess>]
module Foo1673 =
    let foo: Foo1673 = Foo1673.Foo Foo1672.foo
