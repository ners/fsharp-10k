namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5873 = Foo of Foo5872 | Bar

[<RequireQualifiedAccess>]
module Foo5873 =
    let foo: Foo5873 = Foo5873.Foo Foo5872.foo
