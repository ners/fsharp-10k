namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7092 = Foo of Foo7091 | Bar

[<RequireQualifiedAccess>]
module Foo7092 =
    let foo: Foo7092 = Foo7092.Foo Foo7091.foo
