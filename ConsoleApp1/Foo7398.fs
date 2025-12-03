namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7398 = Foo of Foo7397 | Bar

[<RequireQualifiedAccess>]
module Foo7398 =
    let foo: Foo7398 = Foo7398.Foo Foo7397.foo
