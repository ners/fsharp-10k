namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7603 = Foo of Foo7602 | Bar

[<RequireQualifiedAccess>]
module Foo7603 =
    let foo: Foo7603 = Foo7603.Foo Foo7602.foo
