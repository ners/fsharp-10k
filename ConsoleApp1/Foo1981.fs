namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1981 = Foo of Foo1980 | Bar

[<RequireQualifiedAccess>]
module Foo1981 =
    let foo: Foo1981 = Foo1981.Foo Foo1980.foo
