namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4190 = Foo of Foo4189 | Bar

[<RequireQualifiedAccess>]
module Foo4190 =
    let foo: Foo4190 = Foo4190.Foo Foo4189.foo
