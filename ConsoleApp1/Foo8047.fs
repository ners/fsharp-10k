namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8047 = Foo of Foo8046 | Bar

[<RequireQualifiedAccess>]
module Foo8047 =
    let foo: Foo8047 = Foo8047.Foo Foo8046.foo
