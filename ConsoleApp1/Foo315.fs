namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo315 = Foo of Foo314 | Bar

[<RequireQualifiedAccess>]
module Foo315 =
    let foo: Foo315 = Foo315.Foo Foo314.foo
