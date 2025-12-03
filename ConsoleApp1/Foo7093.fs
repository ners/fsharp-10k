namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7093 = Foo of Foo7092 | Bar

[<RequireQualifiedAccess>]
module Foo7093 =
    let foo: Foo7093 = Foo7093.Foo Foo7092.foo
