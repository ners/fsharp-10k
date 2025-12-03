namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo239 = Foo of Foo238 | Bar

[<RequireQualifiedAccess>]
module Foo239 =
    let foo: Foo239 = Foo239.Foo Foo238.foo
