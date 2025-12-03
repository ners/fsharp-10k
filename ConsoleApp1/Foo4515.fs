namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4515 = Foo of Foo4514 | Bar

[<RequireQualifiedAccess>]
module Foo4515 =
    let foo: Foo4515 = Foo4515.Foo Foo4514.foo
