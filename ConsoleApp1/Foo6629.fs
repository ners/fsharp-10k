namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6629 = Foo of Foo6628 | Bar

[<RequireQualifiedAccess>]
module Foo6629 =
    let foo: Foo6629 = Foo6629.Foo Foo6628.foo
