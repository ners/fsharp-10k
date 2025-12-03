namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7959 = Foo of Foo7958 | Bar

[<RequireQualifiedAccess>]
module Foo7959 =
    let foo: Foo7959 = Foo7959.Foo Foo7958.foo
