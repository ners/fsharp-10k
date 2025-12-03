namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4177 = Foo of Foo4176 | Bar

[<RequireQualifiedAccess>]
module Foo4177 =
    let foo: Foo4177 = Foo4177.Foo Foo4176.foo
