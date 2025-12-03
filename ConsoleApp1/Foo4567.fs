namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4567 = Foo of Foo4566 | Bar

[<RequireQualifiedAccess>]
module Foo4567 =
    let foo: Foo4567 = Foo4567.Foo Foo4566.foo
