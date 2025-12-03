namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7349 = Foo of Foo7348 | Bar

[<RequireQualifiedAccess>]
module Foo7349 =
    let foo: Foo7349 = Foo7349.Foo Foo7348.foo
