namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo985 = Foo of Foo984 | Bar

[<RequireQualifiedAccess>]
module Foo985 =
    let foo: Foo985 = Foo985.Foo Foo984.foo
