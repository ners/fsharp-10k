namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7130 = Foo of Foo7129 | Bar

[<RequireQualifiedAccess>]
module Foo7130 =
    let foo: Foo7130 = Foo7130.Foo Foo7129.foo
