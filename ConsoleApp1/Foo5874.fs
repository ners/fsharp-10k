namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5874 = Foo of Foo5873 | Bar

[<RequireQualifiedAccess>]
module Foo5874 =
    let foo: Foo5874 = Foo5874.Foo Foo5873.foo
