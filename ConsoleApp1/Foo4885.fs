namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4885 = Foo of Foo4884 | Bar

[<RequireQualifiedAccess>]
module Foo4885 =
    let foo: Foo4885 = Foo4885.Foo Foo4884.foo
