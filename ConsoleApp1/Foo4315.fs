namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4315 = Foo of Foo4314 | Bar

[<RequireQualifiedAccess>]
module Foo4315 =
    let foo: Foo4315 = Foo4315.Foo Foo4314.foo
