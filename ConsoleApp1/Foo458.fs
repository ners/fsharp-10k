namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo458 = Foo of Foo457 | Bar

[<RequireQualifiedAccess>]
module Foo458 =
    let foo: Foo458 = Foo458.Foo Foo457.foo
