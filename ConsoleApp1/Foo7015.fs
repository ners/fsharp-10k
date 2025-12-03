namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7015 = Foo of Foo7014 | Bar

[<RequireQualifiedAccess>]
module Foo7015 =
    let foo: Foo7015 = Foo7015.Foo Foo7014.foo
