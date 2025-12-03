namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7008 = Foo of Foo7007 | Bar

[<RequireQualifiedAccess>]
module Foo7008 =
    let foo: Foo7008 = Foo7008.Foo Foo7007.foo
