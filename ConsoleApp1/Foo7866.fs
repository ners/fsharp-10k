namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7866 = Foo of Foo7865 | Bar

[<RequireQualifiedAccess>]
module Foo7866 =
    let foo: Foo7866 = Foo7866.Foo Foo7865.foo
