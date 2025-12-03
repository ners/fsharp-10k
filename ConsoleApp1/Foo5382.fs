namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5382 = Foo of Foo5381 | Bar

[<RequireQualifiedAccess>]
module Foo5382 =
    let foo: Foo5382 = Foo5382.Foo Foo5381.foo
