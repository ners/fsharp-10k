namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5892 = Foo of Foo5891 | Bar

[<RequireQualifiedAccess>]
module Foo5892 =
    let foo: Foo5892 = Foo5892.Foo Foo5891.foo
