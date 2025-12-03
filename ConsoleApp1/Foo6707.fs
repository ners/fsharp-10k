namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6707 = Foo of Foo6706 | Bar

[<RequireQualifiedAccess>]
module Foo6707 =
    let foo: Foo6707 = Foo6707.Foo Foo6706.foo
