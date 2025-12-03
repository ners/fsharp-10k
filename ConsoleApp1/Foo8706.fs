namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8706 = Foo of Foo8705 | Bar

[<RequireQualifiedAccess>]
module Foo8706 =
    let foo: Foo8706 = Foo8706.Foo Foo8705.foo
