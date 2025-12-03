namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7655 = Foo of Foo7654 | Bar

[<RequireQualifiedAccess>]
module Foo7655 =
    let foo: Foo7655 = Foo7655.Foo Foo7654.foo
