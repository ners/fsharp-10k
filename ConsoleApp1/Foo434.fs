namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo434 = Foo of Foo433 | Bar

[<RequireQualifiedAccess>]
module Foo434 =
    let foo: Foo434 = Foo434.Foo Foo433.foo
