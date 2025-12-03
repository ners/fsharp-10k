namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo435 = Foo of Foo434 | Bar

[<RequireQualifiedAccess>]
module Foo435 =
    let foo: Foo435 = Foo435.Foo Foo434.foo
