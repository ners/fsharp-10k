namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4522 = Foo of Foo4521 | Bar

[<RequireQualifiedAccess>]
module Foo4522 =
    let foo: Foo4522 = Foo4522.Foo Foo4521.foo
