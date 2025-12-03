namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4199 = Foo of Foo4198 | Bar

[<RequireQualifiedAccess>]
module Foo4199 =
    let foo: Foo4199 = Foo4199.Foo Foo4198.foo
