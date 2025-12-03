namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6699 = Foo of Foo6698 | Bar

[<RequireQualifiedAccess>]
module Foo6699 =
    let foo: Foo6699 = Foo6699.Foo Foo6698.foo
