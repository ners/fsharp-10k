namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7055 = Foo of Foo7054 | Bar

[<RequireQualifiedAccess>]
module Foo7055 =
    let foo: Foo7055 = Foo7055.Foo Foo7054.foo
