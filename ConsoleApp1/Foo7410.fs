namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7410 = Foo of Foo7409 | Bar

[<RequireQualifiedAccess>]
module Foo7410 =
    let foo: Foo7410 = Foo7410.Foo Foo7409.foo
