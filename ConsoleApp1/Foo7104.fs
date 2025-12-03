namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7104 = Foo of Foo7103 | Bar

[<RequireQualifiedAccess>]
module Foo7104 =
    let foo: Foo7104 = Foo7104.Foo Foo7103.foo
