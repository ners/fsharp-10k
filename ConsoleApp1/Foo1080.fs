namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1080 = Foo of Foo1079 | Bar

[<RequireQualifiedAccess>]
module Foo1080 =
    let foo: Foo1080 = Foo1080.Foo Foo1079.foo
