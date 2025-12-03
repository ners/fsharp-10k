namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4957 = Foo of Foo4956 | Bar

[<RequireQualifiedAccess>]
module Foo4957 =
    let foo: Foo4957 = Foo4957.Foo Foo4956.foo
