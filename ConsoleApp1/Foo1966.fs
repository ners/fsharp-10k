namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1966 = Foo of Foo1965 | Bar

[<RequireQualifiedAccess>]
module Foo1966 =
    let foo: Foo1966 = Foo1966.Foo Foo1965.foo
