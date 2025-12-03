namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo171 = Foo of Foo170 | Bar

[<RequireQualifiedAccess>]
module Foo171 =
    let foo: Foo171 = Foo171.Foo Foo170.foo
