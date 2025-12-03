namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7376 = Foo of Foo7375 | Bar

[<RequireQualifiedAccess>]
module Foo7376 =
    let foo: Foo7376 = Foo7376.Foo Foo7375.foo
