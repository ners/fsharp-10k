namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7503 = Foo of Foo7502 | Bar

[<RequireQualifiedAccess>]
module Foo7503 =
    let foo: Foo7503 = Foo7503.Foo Foo7502.foo
