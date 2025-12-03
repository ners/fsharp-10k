namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7718 = Foo of Foo7717 | Bar

[<RequireQualifiedAccess>]
module Foo7718 =
    let foo: Foo7718 = Foo7718.Foo Foo7717.foo
