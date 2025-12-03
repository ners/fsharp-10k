namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7103 = Foo of Foo7102 | Bar

[<RequireQualifiedAccess>]
module Foo7103 =
    let foo: Foo7103 = Foo7103.Foo Foo7102.foo
