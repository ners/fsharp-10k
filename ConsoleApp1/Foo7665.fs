namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7665 = Foo of Foo7664 | Bar

[<RequireQualifiedAccess>]
module Foo7665 =
    let foo: Foo7665 = Foo7665.Foo Foo7664.foo
