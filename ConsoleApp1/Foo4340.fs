namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4340 = Foo of Foo4339 | Bar

[<RequireQualifiedAccess>]
module Foo4340 =
    let foo: Foo4340 = Foo4340.Foo Foo4339.foo
