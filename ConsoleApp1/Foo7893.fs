namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7893 = Foo of Foo7892 | Bar

[<RequireQualifiedAccess>]
module Foo7893 =
    let foo: Foo7893 = Foo7893.Foo Foo7892.foo
