namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4455 = Foo of Foo4454 | Bar

[<RequireQualifiedAccess>]
module Foo4455 =
    let foo: Foo4455 = Foo4455.Foo Foo4454.foo
