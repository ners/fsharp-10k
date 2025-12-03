namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4943 = Foo of Foo4942 | Bar

[<RequireQualifiedAccess>]
module Foo4943 =
    let foo: Foo4943 = Foo4943.Foo Foo4942.foo
