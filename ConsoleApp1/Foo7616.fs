namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7616 = Foo of Foo7615 | Bar

[<RequireQualifiedAccess>]
module Foo7616 =
    let foo: Foo7616 = Foo7616.Foo Foo7615.foo
