namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo933 = Foo of Foo932 | Bar

[<RequireQualifiedAccess>]
module Foo933 =
    let foo: Foo933 = Foo933.Foo Foo932.foo
