namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7944 = Foo of Foo7943 | Bar

[<RequireQualifiedAccess>]
module Foo7944 =
    let foo: Foo7944 = Foo7944.Foo Foo7943.foo
