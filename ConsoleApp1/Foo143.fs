namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo143 = Foo of Foo142 | Bar

[<RequireQualifiedAccess>]
module Foo143 =
    let foo: Foo143 = Foo143.Foo Foo142.foo
