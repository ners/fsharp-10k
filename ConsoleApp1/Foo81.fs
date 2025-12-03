namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo81 = Foo of Foo80 | Bar

[<RequireQualifiedAccess>]
module Foo81 =
    let foo: Foo81 = Foo81.Foo Foo80.foo
