namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3516 = Foo of Foo3515 | Bar

[<RequireQualifiedAccess>]
module Foo3516 =
    let foo: Foo3516 = Foo3516.Foo Foo3515.foo
