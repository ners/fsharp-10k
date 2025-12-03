namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7185 = Foo of Foo7184 | Bar

[<RequireQualifiedAccess>]
module Foo7185 =
    let foo: Foo7185 = Foo7185.Foo Foo7184.foo
