namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4525 = Foo of Foo4524 | Bar

[<RequireQualifiedAccess>]
module Foo4525 =
    let foo: Foo4525 = Foo4525.Foo Foo4524.foo
