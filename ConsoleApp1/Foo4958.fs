namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4958 = Foo of Foo4957 | Bar

[<RequireQualifiedAccess>]
module Foo4958 =
    let foo: Foo4958 = Foo4958.Foo Foo4957.foo
