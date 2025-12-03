namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8196 = Foo of Foo8195 | Bar

[<RequireQualifiedAccess>]
module Foo8196 =
    let foo: Foo8196 = Foo8196.Foo Foo8195.foo
