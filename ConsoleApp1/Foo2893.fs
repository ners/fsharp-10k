namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2893 = Foo of Foo2892 | Bar

[<RequireQualifiedAccess>]
module Foo2893 =
    let foo: Foo2893 = Foo2893.Foo Foo2892.foo
