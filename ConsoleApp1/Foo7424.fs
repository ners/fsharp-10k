namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7424 = Foo of Foo7423 | Bar

[<RequireQualifiedAccess>]
module Foo7424 =
    let foo: Foo7424 = Foo7424.Foo Foo7423.foo
