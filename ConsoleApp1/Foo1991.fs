namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1991 = Foo of Foo1990 | Bar

[<RequireQualifiedAccess>]
module Foo1991 =
    let foo: Foo1991 = Foo1991.Foo Foo1990.foo
