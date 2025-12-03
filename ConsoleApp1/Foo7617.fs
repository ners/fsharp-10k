namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7617 = Foo of Foo7616 | Bar

[<RequireQualifiedAccess>]
module Foo7617 =
    let foo: Foo7617 = Foo7617.Foo Foo7616.foo
