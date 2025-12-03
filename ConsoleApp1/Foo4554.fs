namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4554 = Foo of Foo4553 | Bar

[<RequireQualifiedAccess>]
module Foo4554 =
    let foo: Foo4554 = Foo4554.Foo Foo4553.foo
