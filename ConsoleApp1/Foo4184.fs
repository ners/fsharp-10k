namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4184 = Foo of Foo4183 | Bar

[<RequireQualifiedAccess>]
module Foo4184 =
    let foo: Foo4184 = Foo4184.Foo Foo4183.foo
