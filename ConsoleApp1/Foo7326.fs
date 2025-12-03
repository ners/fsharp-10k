namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7326 = Foo of Foo7325 | Bar

[<RequireQualifiedAccess>]
module Foo7326 =
    let foo: Foo7326 = Foo7326.Foo Foo7325.foo
