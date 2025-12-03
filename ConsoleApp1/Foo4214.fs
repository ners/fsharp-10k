namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4214 = Foo of Foo4213 | Bar

[<RequireQualifiedAccess>]
module Foo4214 =
    let foo: Foo4214 = Foo4214.Foo Foo4213.foo
