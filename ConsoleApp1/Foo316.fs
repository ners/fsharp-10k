namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo316 = Foo of Foo315 | Bar

[<RequireQualifiedAccess>]
module Foo316 =
    let foo: Foo316 = Foo316.Foo Foo315.foo
