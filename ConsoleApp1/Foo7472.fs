namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7472 = Foo of Foo7471 | Bar

[<RequireQualifiedAccess>]
module Foo7472 =
    let foo: Foo7472 = Foo7472.Foo Foo7471.foo
