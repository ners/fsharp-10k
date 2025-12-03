namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7348 = Foo of Foo7347 | Bar

[<RequireQualifiedAccess>]
module Foo7348 =
    let foo: Foo7348 = Foo7348.Foo Foo7347.foo
