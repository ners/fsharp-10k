namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo122 = Foo of Foo121 | Bar

[<RequireQualifiedAccess>]
module Foo122 =
    let foo: Foo122 = Foo122.Foo Foo121.foo
