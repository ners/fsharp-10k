namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7803 = Foo of Foo7802 | Bar

[<RequireQualifiedAccess>]
module Foo7803 =
    let foo: Foo7803 = Foo7803.Foo Foo7802.foo
