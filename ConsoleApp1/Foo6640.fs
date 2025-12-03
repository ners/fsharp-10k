namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6640 = Foo of Foo6639 | Bar

[<RequireQualifiedAccess>]
module Foo6640 =
    let foo: Foo6640 = Foo6640.Foo Foo6639.foo
