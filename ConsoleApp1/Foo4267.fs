namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4267 = Foo of Foo4266 | Bar

[<RequireQualifiedAccess>]
module Foo4267 =
    let foo: Foo4267 = Foo4267.Foo Foo4266.foo
