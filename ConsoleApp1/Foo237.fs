namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo237 = Foo of Foo236 | Bar

[<RequireQualifiedAccess>]
module Foo237 =
    let foo: Foo237 = Foo237.Foo Foo236.foo
