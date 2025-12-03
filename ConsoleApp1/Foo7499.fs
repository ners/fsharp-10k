namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7499 = Foo of Foo7498 | Bar

[<RequireQualifiedAccess>]
module Foo7499 =
    let foo: Foo7499 = Foo7499.Foo Foo7498.foo
