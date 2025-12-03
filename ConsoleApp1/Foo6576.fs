namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6576 = Foo of Foo6575 | Bar

[<RequireQualifiedAccess>]
module Foo6576 =
    let foo: Foo6576 = Foo6576.Foo Foo6575.foo
