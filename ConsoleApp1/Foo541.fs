namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo541 = Foo of Foo540 | Bar

[<RequireQualifiedAccess>]
module Foo541 =
    let foo: Foo541 = Foo541.Foo Foo540.foo
