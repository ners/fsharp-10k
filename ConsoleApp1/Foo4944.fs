namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4944 = Foo of Foo4943 | Bar

[<RequireQualifiedAccess>]
module Foo4944 =
    let foo: Foo4944 = Foo4944.Foo Foo4943.foo
