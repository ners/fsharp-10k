namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6784 = Foo of Foo6783 | Bar

[<RequireQualifiedAccess>]
module Foo6784 =
    let foo: Foo6784 = Foo6784.Foo Foo6783.foo
