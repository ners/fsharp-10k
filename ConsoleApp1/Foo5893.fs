namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5893 = Foo of Foo5892 | Bar

[<RequireQualifiedAccess>]
module Foo5893 =
    let foo: Foo5893 = Foo5893.Foo Foo5892.foo
