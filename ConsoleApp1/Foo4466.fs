namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4466 = Foo of Foo4465 | Bar

[<RequireQualifiedAccess>]
module Foo4466 =
    let foo: Foo4466 = Foo4466.Foo Foo4465.foo
