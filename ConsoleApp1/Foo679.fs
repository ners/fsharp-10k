namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo679 = Foo of Foo678 | Bar

[<RequireQualifiedAccess>]
module Foo679 =
    let foo: Foo679 = Foo679.Foo Foo678.foo
