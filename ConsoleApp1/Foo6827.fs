namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6827 = Foo of Foo6826 | Bar

[<RequireQualifiedAccess>]
module Foo6827 =
    let foo: Foo6827 = Foo6827.Foo Foo6826.foo
