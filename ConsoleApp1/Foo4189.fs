namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4189 = Foo of Foo4188 | Bar

[<RequireQualifiedAccess>]
module Foo4189 =
    let foo: Foo4189 = Foo4189.Foo Foo4188.foo
