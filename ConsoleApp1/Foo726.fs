namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo726 = Foo of Foo725 | Bar

[<RequireQualifiedAccess>]
module Foo726 =
    let foo: Foo726 = Foo726.Foo Foo725.foo
