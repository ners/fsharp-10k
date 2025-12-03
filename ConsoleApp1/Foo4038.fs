namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4038 = Foo of Foo4037 | Bar

[<RequireQualifiedAccess>]
module Foo4038 =
    let foo: Foo4038 = Foo4038.Foo Foo4037.foo
