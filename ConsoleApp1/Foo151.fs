namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo151 = Foo of Foo150 | Bar

[<RequireQualifiedAccess>]
module Foo151 =
    let foo: Foo151 = Foo151.Foo Foo150.foo
