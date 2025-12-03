namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4175 = Foo of Foo4174 | Bar

[<RequireQualifiedAccess>]
module Foo4175 =
    let foo: Foo4175 = Foo4175.Foo Foo4174.foo
