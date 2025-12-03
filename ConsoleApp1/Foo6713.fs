namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6713 = Foo of Foo6712 | Bar

[<RequireQualifiedAccess>]
module Foo6713 =
    let foo: Foo6713 = Foo6713.Foo Foo6712.foo
