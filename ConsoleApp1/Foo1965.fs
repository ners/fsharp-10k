namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1965 = Foo of Foo1964 | Bar

[<RequireQualifiedAccess>]
module Foo1965 =
    let foo: Foo1965 = Foo1965.Foo Foo1964.foo
