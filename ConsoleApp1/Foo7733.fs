namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7733 = Foo of Foo7732 | Bar

[<RequireQualifiedAccess>]
module Foo7733 =
    let foo: Foo7733 = Foo7733.Foo Foo7732.foo
