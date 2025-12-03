namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4266 = Foo of Foo4265 | Bar

[<RequireQualifiedAccess>]
module Foo4266 =
    let foo: Foo4266 = Foo4266.Foo Foo4265.foo
