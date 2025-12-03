namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1014 = Foo of Foo1013 | Bar

[<RequireQualifiedAccess>]
module Foo1014 =
    let foo: Foo1014 = Foo1014.Foo Foo1013.foo
