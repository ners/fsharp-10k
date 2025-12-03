namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7534 = Foo of Foo7533 | Bar

[<RequireQualifiedAccess>]
module Foo7534 =
    let foo: Foo7534 = Foo7534.Foo Foo7533.foo
