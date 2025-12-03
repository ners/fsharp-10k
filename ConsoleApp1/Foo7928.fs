namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7928 = Foo of Foo7927 | Bar

[<RequireQualifiedAccess>]
module Foo7928 =
    let foo: Foo7928 = Foo7928.Foo Foo7927.foo
