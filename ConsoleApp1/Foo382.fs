namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo382 = Foo of Foo381 | Bar

[<RequireQualifiedAccess>]
module Foo382 =
    let foo: Foo382 = Foo382.Foo Foo381.foo
