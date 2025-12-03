namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4666 = Foo of Foo4665 | Bar

[<RequireQualifiedAccess>]
module Foo4666 =
    let foo: Foo4666 = Foo4666.Foo Foo4665.foo
