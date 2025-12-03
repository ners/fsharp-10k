namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8120 = Foo of Foo8119 | Bar

[<RequireQualifiedAccess>]
module Foo8120 =
    let foo: Foo8120 = Foo8120.Foo Foo8119.foo
