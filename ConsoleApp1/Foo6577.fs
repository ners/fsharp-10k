namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6577 = Foo of Foo6576 | Bar

[<RequireQualifiedAccess>]
module Foo6577 =
    let foo: Foo6577 = Foo6577.Foo Foo6576.foo
