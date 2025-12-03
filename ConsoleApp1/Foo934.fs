namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo934 = Foo of Foo933 | Bar

[<RequireQualifiedAccess>]
module Foo934 =
    let foo: Foo934 = Foo934.Foo Foo933.foo
