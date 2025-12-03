namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo700 = Foo of Foo699 | Bar

[<RequireQualifiedAccess>]
module Foo700 =
    let foo: Foo700 = Foo700.Foo Foo699.foo
