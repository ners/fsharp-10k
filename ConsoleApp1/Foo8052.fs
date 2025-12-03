namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8052 = Foo of Foo8051 | Bar

[<RequireQualifiedAccess>]
module Foo8052 =
    let foo: Foo8052 = Foo8052.Foo Foo8051.foo
