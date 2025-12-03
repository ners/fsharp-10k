namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo455 = Foo of Foo454 | Bar

[<RequireQualifiedAccess>]
module Foo455 =
    let foo: Foo455 = Foo455.Foo Foo454.foo
