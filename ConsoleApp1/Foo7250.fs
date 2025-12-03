namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7250 = Foo of Foo7249 | Bar

[<RequireQualifiedAccess>]
module Foo7250 =
    let foo: Foo7250 = Foo7250.Foo Foo7249.foo
