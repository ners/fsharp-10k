namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4339 = Foo of Foo4338 | Bar

[<RequireQualifiedAccess>]
module Foo4339 =
    let foo: Foo4339 = Foo4339.Foo Foo4338.foo
