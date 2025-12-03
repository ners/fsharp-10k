namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7176 = Foo of Foo7175 | Bar

[<RequireQualifiedAccess>]
module Foo7176 =
    let foo: Foo7176 = Foo7176.Foo Foo7175.foo
