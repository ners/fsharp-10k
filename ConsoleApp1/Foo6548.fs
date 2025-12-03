namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6548 = Foo of Foo6547 | Bar

[<RequireQualifiedAccess>]
module Foo6548 =
    let foo: Foo6548 = Foo6548.Foo Foo6547.foo
