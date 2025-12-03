namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8919 = Foo of Foo8918 | Bar

[<RequireQualifiedAccess>]
module Foo8919 =
    let foo: Foo8919 = Foo8919.Foo Foo8918.foo
