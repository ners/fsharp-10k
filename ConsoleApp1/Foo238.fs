namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo238 = Foo of Foo237 | Bar

[<RequireQualifiedAccess>]
module Foo238 =
    let foo: Foo238 = Foo238.Foo Foo237.foo
