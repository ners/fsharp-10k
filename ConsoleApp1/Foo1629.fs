namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1629 = Foo of Foo1628 | Bar

[<RequireQualifiedAccess>]
module Foo1629 =
    let foo: Foo1629 = Foo1629.Foo Foo1628.foo
