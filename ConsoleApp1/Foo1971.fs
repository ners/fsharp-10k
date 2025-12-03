namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1971 = Foo of Foo1970 | Bar

[<RequireQualifiedAccess>]
module Foo1971 =
    let foo: Foo1971 = Foo1971.Foo Foo1970.foo
