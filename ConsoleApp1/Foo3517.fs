namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3517 = Foo of Foo3516 | Bar

[<RequireQualifiedAccess>]
module Foo3517 =
    let foo: Foo3517 = Foo3517.Foo Foo3516.foo
