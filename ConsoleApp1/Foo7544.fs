namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7544 = Foo of Foo7543 | Bar

[<RequireQualifiedAccess>]
module Foo7544 =
    let foo: Foo7544 = Foo7544.Foo Foo7543.foo
