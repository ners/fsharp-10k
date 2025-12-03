namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo680 = Foo of Foo679 | Bar

[<RequireQualifiedAccess>]
module Foo680 =
    let foo: Foo680 = Foo680.Foo Foo679.foo
