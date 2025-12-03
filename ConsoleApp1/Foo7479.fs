namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7479 = Foo of Foo7478 | Bar

[<RequireQualifiedAccess>]
module Foo7479 =
    let foo: Foo7479 = Foo7479.Foo Foo7478.foo
