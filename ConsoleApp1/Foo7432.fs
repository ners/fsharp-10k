namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7432 = Foo of Foo7431 | Bar

[<RequireQualifiedAccess>]
module Foo7432 =
    let foo: Foo7432 = Foo7432.Foo Foo7431.foo
