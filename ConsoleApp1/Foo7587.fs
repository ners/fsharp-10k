namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7587 = Foo of Foo7586 | Bar

[<RequireQualifiedAccess>]
module Foo7587 =
    let foo: Foo7587 = Foo7587.Foo Foo7586.foo
