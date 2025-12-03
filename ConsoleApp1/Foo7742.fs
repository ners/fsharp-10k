namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7742 = Foo of Foo7741 | Bar

[<RequireQualifiedAccess>]
module Foo7742 =
    let foo: Foo7742 = Foo7742.Foo Foo7741.foo
