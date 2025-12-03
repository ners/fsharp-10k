namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo277 = Foo of Foo276 | Bar

[<RequireQualifiedAccess>]
module Foo277 =
    let foo: Foo277 = Foo277.Foo Foo276.foo
