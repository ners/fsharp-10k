namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8708 = Foo of Foo8707 | Bar

[<RequireQualifiedAccess>]
module Foo8708 =
    let foo: Foo8708 = Foo8708.Foo Foo8707.foo
