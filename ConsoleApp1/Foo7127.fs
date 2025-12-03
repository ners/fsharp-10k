namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7127 = Foo of Foo7126 | Bar

[<RequireQualifiedAccess>]
module Foo7127 =
    let foo: Foo7127 = Foo7127.Foo Foo7126.foo
