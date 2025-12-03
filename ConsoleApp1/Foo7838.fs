namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7838 = Foo of Foo7837 | Bar

[<RequireQualifiedAccess>]
module Foo7838 =
    let foo: Foo7838 = Foo7838.Foo Foo7837.foo
