namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7094 = Foo of Foo7093 | Bar

[<RequireQualifiedAccess>]
module Foo7094 =
    let foo: Foo7094 = Foo7094.Foo Foo7093.foo
