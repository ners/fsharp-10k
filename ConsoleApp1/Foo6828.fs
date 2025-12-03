namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6828 = Foo of Foo6827 | Bar

[<RequireQualifiedAccess>]
module Foo6828 =
    let foo: Foo6828 = Foo6828.Foo Foo6827.foo
