namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4667 = Foo of Foo4666 | Bar

[<RequireQualifiedAccess>]
module Foo4667 =
    let foo: Foo4667 = Foo4667.Foo Foo4666.foo
