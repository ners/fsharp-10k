namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8263 = Foo of Foo8262 | Bar

[<RequireQualifiedAccess>]
module Foo8263 =
    let foo: Foo8263 = Foo8263.Foo Foo8262.foo
