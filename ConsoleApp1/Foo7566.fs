namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7566 = Foo of Foo7565 | Bar

[<RequireQualifiedAccess>]
module Foo7566 =
    let foo: Foo7566 = Foo7566.Foo Foo7565.foo
