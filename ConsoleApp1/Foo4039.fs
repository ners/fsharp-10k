namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4039 = Foo of Foo4038 | Bar

[<RequireQualifiedAccess>]
module Foo4039 =
    let foo: Foo4039 = Foo4039.Foo Foo4038.foo
