namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8516 = Foo of Foo8515 | Bar

[<RequireQualifiedAccess>]
module Foo8516 =
    let foo: Foo8516 = Foo8516.Foo Foo8515.foo
