namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo267 = Foo of Foo266 | Bar

[<RequireQualifiedAccess>]
module Foo267 =
    let foo: Foo267 = Foo267.Foo Foo266.foo
