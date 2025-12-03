namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8707 = Foo of Foo8706 | Bar

[<RequireQualifiedAccess>]
module Foo8707 =
    let foo: Foo8707 = Foo8707.Foo Foo8706.foo
