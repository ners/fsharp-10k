namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7090 = Foo of Foo7089 | Bar

[<RequireQualifiedAccess>]
module Foo7090 =
    let foo: Foo7090 = Foo7090.Foo Foo7089.foo
