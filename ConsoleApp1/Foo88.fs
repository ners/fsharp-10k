namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo88 = Foo of Foo87 | Bar

[<RequireQualifiedAccess>]
module Foo88 =
    let foo: Foo88 = Foo88.Foo Foo87.foo
