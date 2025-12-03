namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7091 = Foo of Foo7090 | Bar

[<RequireQualifiedAccess>]
module Foo7091 =
    let foo: Foo7091 = Foo7091.Foo Foo7090.foo
