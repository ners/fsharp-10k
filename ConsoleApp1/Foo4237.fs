namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4237 = Foo of Foo4236 | Bar

[<RequireQualifiedAccess>]
module Foo4237 =
    let foo: Foo4237 = Foo4237.Foo Foo4236.foo
