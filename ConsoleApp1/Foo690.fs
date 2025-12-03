namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo690 = Foo of Foo689 | Bar

[<RequireQualifiedAccess>]
module Foo690 =
    let foo: Foo690 = Foo690.Foo Foo689.foo
