namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo289 = Foo of Foo288 | Bar

[<RequireQualifiedAccess>]
module Foo289 =
    let foo: Foo289 = Foo289.Foo Foo288.foo
