namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7734 = Foo of Foo7733 | Bar

[<RequireQualifiedAccess>]
module Foo7734 =
    let foo: Foo7734 = Foo7734.Foo Foo7733.foo
