namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9992 = Foo of Foo9991 | Bar

[<RequireQualifiedAccess>]
module Foo9992 =
    let foo: Foo9992 = Foo9992.Foo Foo9991.foo
