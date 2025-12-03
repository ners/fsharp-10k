namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2055 = Foo of Foo2054 | Bar

[<RequireQualifiedAccess>]
module Foo2055 =
    let foo: Foo2055 = Foo2055.Foo Foo2054.foo
