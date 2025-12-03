namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6570 = Foo of Foo6569 | Bar

[<RequireQualifiedAccess>]
module Foo6570 =
    let foo: Foo6570 = Foo6570.Foo Foo6569.foo
