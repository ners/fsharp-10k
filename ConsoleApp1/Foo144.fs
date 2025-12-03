namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo144 = Foo of Foo143 | Bar

[<RequireQualifiedAccess>]
module Foo144 =
    let foo: Foo144 = Foo144.Foo Foo143.foo
