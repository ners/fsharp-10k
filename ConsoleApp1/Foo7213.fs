namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7213 = Foo of Foo7212 | Bar

[<RequireQualifiedAccess>]
module Foo7213 =
    let foo: Foo7213 = Foo7213.Foo Foo7212.foo
