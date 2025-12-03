namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7666 = Foo of Foo7665 | Bar

[<RequireQualifiedAccess>]
module Foo7666 =
    let foo: Foo7666 = Foo7666.Foo Foo7665.foo
