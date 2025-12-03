namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo363 = Foo of Foo362 | Bar

[<RequireQualifiedAccess>]
module Foo363 =
    let foo: Foo363 = Foo363.Foo Foo362.foo
