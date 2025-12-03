namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7347 = Foo of Foo7346 | Bar

[<RequireQualifiedAccess>]
module Foo7347 =
    let foo: Foo7347 = Foo7347.Foo Foo7346.foo
