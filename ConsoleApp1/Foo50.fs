namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo50 = Foo of Foo49 | Bar

[<RequireQualifiedAccess>]
module Foo50 =
    let foo: Foo50 = Foo50.Foo Foo49.foo
