namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo298 = Foo of Foo297 | Bar

[<RequireQualifiedAccess>]
module Foo298 =
    let foo: Foo298 = Foo298.Foo Foo297.foo
