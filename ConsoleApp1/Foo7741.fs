namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7741 = Foo of Foo7740 | Bar

[<RequireQualifiedAccess>]
module Foo7741 =
    let foo: Foo7741 = Foo7741.Foo Foo7740.foo
