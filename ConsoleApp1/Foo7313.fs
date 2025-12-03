namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7313 = Foo of Foo7312 | Bar

[<RequireQualifiedAccess>]
module Foo7313 =
    let foo: Foo7313 = Foo7313.Foo Foo7312.foo
