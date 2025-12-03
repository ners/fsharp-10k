namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4607 = Foo of Foo4606 | Bar

[<RequireQualifiedAccess>]
module Foo4607 =
    let foo: Foo4607 = Foo4607.Foo Foo4606.foo
