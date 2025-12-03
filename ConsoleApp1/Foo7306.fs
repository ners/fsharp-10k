namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7306 = Foo of Foo7305 | Bar

[<RequireQualifiedAccess>]
module Foo7306 =
    let foo: Foo7306 = Foo7306.Foo Foo7305.foo
