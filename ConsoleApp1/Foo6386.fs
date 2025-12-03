namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6386 = Foo of Foo6385 | Bar

[<RequireQualifiedAccess>]
module Foo6386 =
    let foo: Foo6386 = Foo6386.Foo Foo6385.foo
