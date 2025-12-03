namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7938 = Foo of Foo7937 | Bar

[<RequireQualifiedAccess>]
module Foo7938 =
    let foo: Foo7938 = Foo7938.Foo Foo7937.foo
