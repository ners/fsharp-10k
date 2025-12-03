namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4927 = Foo of Foo4926 | Bar

[<RequireQualifiedAccess>]
module Foo4927 =
    let foo: Foo4927 = Foo4927.Foo Foo4926.foo
