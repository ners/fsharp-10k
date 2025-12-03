namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6846 = Foo of Foo6845 | Bar

[<RequireQualifiedAccess>]
module Foo6846 =
    let foo: Foo6846 = Foo6846.Foo Foo6845.foo
