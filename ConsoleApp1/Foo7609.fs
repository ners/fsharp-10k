namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7609 = Foo of Foo7608 | Bar

[<RequireQualifiedAccess>]
module Foo7609 =
    let foo: Foo7609 = Foo7609.Foo Foo7608.foo
