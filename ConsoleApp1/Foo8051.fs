namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8051 = Foo of Foo8050 | Bar

[<RequireQualifiedAccess>]
module Foo8051 =
    let foo: Foo8051 = Foo8051.Foo Foo8050.foo
