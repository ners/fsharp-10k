namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4393 = Foo of Foo4392 | Bar

[<RequireQualifiedAccess>]
module Foo4393 =
    let foo: Foo4393 = Foo4393.Foo Foo4392.foo
