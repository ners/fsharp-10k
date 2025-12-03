namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7290 = Foo of Foo7289 | Bar

[<RequireQualifiedAccess>]
module Foo7290 =
    let foo: Foo7290 = Foo7290.Foo Foo7289.foo
